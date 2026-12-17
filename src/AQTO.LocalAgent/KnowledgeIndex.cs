using System.Security.Cryptography;
using System.Text.Json;

public sealed class KnowledgeIndex
{
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".docx", ".doc", ".xlsx", ".xls", ".txt", ".md", ".rtf", ".csv"
    };

    private readonly string _indexPath;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private List<KnowledgeDocument> _documents = new();

    public KnowledgeIndex()
    {
        var dataRoot = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AQTO", "knowledge");
        Directory.CreateDirectory(dataRoot);
        _indexPath = Path.Combine(dataRoot, "index.json");
        LoadIndex();
    }

    public object GetStatus()
    {
        var root = GetConfiguredRoot();
        DateTimeOffset? lastScan = _documents.Count == 0 ? null : _documents.Max(x => x.ScannedAtUtc);
        return new
        {
            configured = root is not null,
            sourceName = root is null ? null : Path.GetFileName(root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)),
            indexedFileCount = _documents.Count,
            lastScanUtc = lastScan,
            supportedExtensions = SupportedExtensions.OrderBy(x => x).ToArray(),
            mode = "read-only-metadata-scan",
            extractionStatus = "metadata-only; text and table extraction is not implemented yet"
        };
    }

    public async Task<object> ScanAsync(CancellationToken cancellationToken)
    {
        var root = GetConfiguredRoot() ??
            throw new InvalidOperationException("Set AQTO_KNOWLEDGE_ROOT to the local reference folder.");

        if (!Directory.Exists(root))
            throw new InvalidOperationException("AQTO_KNOWLEDGE_ROOT does not point to an existing directory.");

        await _gate.WaitAsync(cancellationToken);
        try
        {
            var found = new List<KnowledgeDocument>();
            var errors = new List<string>();
            var pending = new Stack<string>();
            pending.Push(root);

            while (pending.Count > 0)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var current = pending.Pop();

                IEnumerable<string> directories;
                IEnumerable<string> files;
                try
                {
                    directories = Directory.EnumerateDirectories(current).ToArray();
                    files = Directory.EnumerateFiles(current).ToArray();
                }
                catch (UnauthorizedAccessException)
                {
                    errors.Add(ToRelative(root, current) + ": access denied");
                    continue;
                }
                catch (IOException)
                {
                    errors.Add(ToRelative(root, current) + ": I/O error");
                    continue;
                }

                foreach (var directory in directories)
                {
                    try
                    {
                        var attributes = File.GetAttributes(directory);
                        if ((attributes & FileAttributes.ReparsePoint) == 0)
                            pending.Push(directory);
                    }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                    {
                        errors.Add(ToRelative(root, directory) + ": cannot inspect directory");
                    }
                }

                foreach (var file in files)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    if (!SupportedExtensions.Contains(Path.GetExtension(file)))
                        continue;

                    try
                    {
                        var attributes = File.GetAttributes(file);
                        if ((attributes & FileAttributes.ReparsePoint) != 0)
                            continue;

                        var info = new FileInfo(file);
                        await using var stream = new FileStream(file, FileMode.Open, FileAccess.Read,
                            FileShare.ReadWrite | FileShare.Delete, 1024 * 64,
                            FileOptions.Asynchronous | FileOptions.SequentialScan);
                        var hash = await SHA256.HashDataAsync(stream, cancellationToken);
                        found.Add(new KnowledgeDocument(
                            ToRelative(root, file),
                            Path.GetFileName(file),
                            Path.GetExtension(file).ToLowerInvariant(),
                            info.Length,
                            info.LastWriteTimeUtc,
                            Convert.ToHexString(hash),
                            DateTimeOffset.UtcNow));
                    }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                    {
                        errors.Add(ToRelative(root, file) + ": cannot read file metadata/content hash");
                    }
                }
            }

            _documents = found.OrderBy(x => x.RelativePath, StringComparer.OrdinalIgnoreCase).ToList();
            await SaveIndexAsync(cancellationToken);

            return new
            {
                success = true,
                mode = "read-only",
                scannedFileCount = found.Count,
                errorCount = errors.Count,
                errors = errors.Take(100).ToArray(),
                duplicateContentGroups = found
                    .GroupBy(x => x.Sha256, StringComparer.OrdinalIgnoreCase)
                    .Where(g => g.Count() > 1)
                    .Select(g => new { sha256 = g.Key, files = g.Select(x => x.RelativePath).ToArray() })
                    .ToArray(),
                message = "File discovery and SHA-256 indexing completed. Document text/table extraction is a separate pending phase."
            };
        }
        finally
        {
            _gate.Release();
        }
    }

    public object Search(string query, int limit)
    {
        var terms = query.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var results = _documents
            .Select(document => new
            {
                Document = document,
                Score = terms.Sum(term =>
                    (document.FileName.Contains(term, StringComparison.OrdinalIgnoreCase) ? 3 : 0) +
                    (document.RelativePath.Contains(term, StringComparison.OrdinalIgnoreCase) ? 1 : 0))
            })
            .Where(x => x.Score > 0)
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.Document.RelativePath, StringComparer.OrdinalIgnoreCase)
            .Take(limit)
            .Select(x => new
            {
                relativePath = x.Document.RelativePath,
                fileName = x.Document.FileName,
                extension = x.Document.Extension,
                sizeBytes = x.Document.SizeBytes,
                lastModifiedUtc = x.Document.LastModifiedUtc,
                sha256 = x.Document.Sha256,
                matchScore = x.Score,
                extractionStatus = "not-extracted"
            })
            .ToArray();

        return new
        {
            query,
            count = results.Length,
            results,
            note = "Search currently matches indexed file names and paths only; full-text search is not yet available."
        };
    }

    private static string? GetConfiguredRoot()
    {
        var value = Environment.GetEnvironmentVariable("AQTO_KNOWLEDGE_ROOT");
        return string.IsNullOrWhiteSpace(value) ? null : Path.GetFullPath(value.Trim());
    }

    private static string ToRelative(string root, string path) =>
        Path.GetRelativePath(root, path).Replace(Path.DirectorySeparatorChar, '/');

    private void LoadIndex()
    {
        try
        {
            if (File.Exists(_indexPath))
                _documents = JsonSerializer.Deserialize<List<KnowledgeDocument>>(File.ReadAllText(_indexPath)) ?? new();
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            _documents = new();
        }
    }

    private async Task SaveIndexAsync(CancellationToken cancellationToken)
    {
        var temporaryPath = _indexPath + ".tmp";
        var json = JsonSerializer.Serialize(_documents, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(temporaryPath, json, cancellationToken);
        File.Move(temporaryPath, _indexPath, true);
    }

    private sealed record KnowledgeDocument(
        string RelativePath,
        string FileName,
        string Extension,
        long SizeBytes,
        DateTime LastModifiedUtc,
        string Sha256,
        DateTimeOffset ScannedAtUtc);
}
