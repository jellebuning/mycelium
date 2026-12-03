using Mycelium.WorkerService.Core.DiskCleanup.Models;

namespace Mycelium.WorkerService.Core.DiskCleanup;

public sealed class DirectoryCleaner(IFileSystem fileSystem, Func<FileSystemEntry, bool>? isProtected = null)
{
    public DirectoryCleanResult Clean(string root, TimeSpan minimumAge, DateTime nowUtc, CancellationToken cancellationToken)
    {
        var result = new Counters();

        if (!fileSystem.DirectoryExists(root))
        {
            return result.ToResult();
        }

        if (fileSystem.IsLink(root))
        {
            result.Errors.Add($"{root}: target is a link and was not cleaned");
            return result.ToResult();
        }

        CleanDirectory(root, nowUtc - minimumAge, DateTime.MinValue, isRoot: true, result, cancellationToken);
        return result.ToResult();
    }

    public long Measure(string root, CancellationToken cancellationToken)
    {
        if (!fileSystem.DirectoryExists(root) || fileSystem.IsLink(root))
        {
            return 0;
        }

        var total = 0L;
        var pending = new Stack<string>();
        pending.Push(root);

        while (pending.Count > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();

            IReadOnlyList<FileSystemEntry> entries;
            try
            {
                entries = fileSystem.GetEntries(pending.Pop());
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                continue;
            }

            foreach (var entry in entries.Where(e => !e.IsLink))
            {
                if (entry.IsDirectory)
                {
                    pending.Push(entry.FullPath);
                }
                else
                {
                    total += entry.Length;
                }
            }
        }

        return total;
    }

    private bool CleanDirectory(string directory, DateTime cutoffUtc, DateTime directoryLastWriteUtc, bool isRoot, Counters result, CancellationToken cancellationToken)
    {
        IReadOnlyList<FileSystemEntry> entries;
        try
        {
            entries = fileSystem.GetEntries(directory);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            result.Errors.Add($"{directory}: {ex.Message}");
            return false;
        }

        var isEmpty = true;
        foreach (var entry in entries)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (entry.IsLink)
            {
                result.FilesSkipped++;
                isEmpty = false;
                continue;
            }

            if (isProtected?.Invoke(entry) == true)
            {
                result.FilesSkipped++;
                isEmpty = false;
                continue;
            }

            if (entry.IsDirectory)
            {
                if (fileSystem.IsLink(entry.FullPath))
                {
                    result.FilesSkipped++;
                    isEmpty = false;
                    continue;
                }

                var emptied = CleanDirectory(entry.FullPath, cutoffUtc, entry.LastWriteTimeUtc, false, result, cancellationToken);
                if (!emptied)
                {
                    isEmpty = false;
                }

                continue;
            }

            if (entry.LastWriteTimeUtc > cutoffUtc)
            {
                isEmpty = false;
                continue;
            }

            try
            {
                fileSystem.DeleteFile(entry.FullPath);
                result.BytesFreed += entry.Length;
                result.FilesDeleted++;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                result.FilesSkipped++;
                isEmpty = false;
            }
        }

        if (isRoot || !isEmpty || directoryLastWriteUtc > cutoffUtc)
        {
            return false;
        }

        try
        {
            fileSystem.DeleteEmptyDirectory(directory);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    private sealed class Counters
    {
        public long BytesFreed;
        public int FilesDeleted;
        public int FilesSkipped;
        public List<string> Errors { get; } = [];

        public DirectoryCleanResult ToResult() => new(BytesFreed, FilesDeleted, FilesSkipped, Errors);
    }
}
