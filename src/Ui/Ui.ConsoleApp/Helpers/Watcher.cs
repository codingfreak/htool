namespace codingfreaks.htool.Helpers
{
    using System.Threading.Channels;

    using Spectre.Console;

    /// <summary>
    /// Watches a folder and processes each file once it is fully written.
    /// </summary>
    internal sealed class Watcher : IDisposable
    {
        #region member vars

        private readonly Channel<string> _queue = Channel.CreateUnbounded<string>();
        private readonly FileSystemWatcher _watcher;

        #endregion

        #region constructors and destructors

        /// <summary>
        /// Initializes the watcher for the given folder and filter.
        /// </summary>
        public Watcher(string path, string filter = "*.*")
        {
            _watcher = new FileSystemWatcher(path, filter)
            {
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size,
                IncludeSubdirectories = true,
                InternalBufferSize = 64 * 1024
            };
            _watcher.Created += (_, e) => _queue.Writer.TryWrite(e.FullPath);
            _watcher.Changed += (_, e) => _queue.Writer.TryWrite(e.FullPath);
            _watcher.Renamed += (_, e) => _queue.Writer.TryWrite(e.FullPath);
            _watcher.Error += (_, e) =>  Console.Error.WriteLine(e.GetException());
        }

        #endregion

        #region explicit interfaces

        /// <inheritdoc />
        public void Dispose()
        {
            _watcher.Dispose();
        }

        #endregion

        #region methods

        /// <summary>
        /// Starts watching and handles files until cancellation is requested.
        /// </summary>
        public async Task RunAsync(Func<FileInfo, Task> handler, CancellationToken cancellationToken)
        {
            _watcher.EnableRaisingEvents = true;
            await foreach (var file in _queue.Reader.ReadAllAsync(cancellationToken))
            {
                // Collapse duplicates that are already queued
                var files = new HashSet<string>
                {
                    file
                };
                await Task.Delay(500, cancellationToken);
                while (_queue.Reader.TryRead(out var next))
                {
                    files.Add(next);
                }
                foreach (var item in files.Where(File.Exists))
                {
                    var info = new FileInfo(item);
                    if (IsReady(item))
                    {
                        await handler(info);
                    }
                    else
                    {
                        _queue.Writer.TryWrite(item);
                    }
                }
            }
        }

        /// <summary>
        /// Checks whether the file can be opened exclusively.
        /// </summary>
        private static bool IsReady(string path)
        {
            try
            {
                using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    return true;
                }
            }
            catch (IOException)
            {
                return false;
            }
        }

        #endregion
    }
}
