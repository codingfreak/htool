namespace codingfreaks.htool.Helpers
{
    using System.Collections.Concurrent;
    using System.Threading.Channels;

    using Models;

    /// <summary>
    /// Watches a folder and processes each file once it is fully written.
    /// </summary>
    internal sealed class Watcher : IDisposable
    {
        #region member vars

        private readonly Channel<string> _queue = Channel.CreateUnbounded<string>();

        /// <summary>
        /// The debounce timers by the full path of the file.
        /// </summary>
        private readonly ConcurrentDictionary<string, Timer> _timers = new(StringComparer.OrdinalIgnoreCase);

        private readonly FileSystemWatcher _watcher;

        /// <summary>
        /// Occurs when any event on the internal file watcher occurs.
        /// </summary>
        public EventHandler<WatcherEventArgs> WatcherEventOccured;

        #endregion

        #region constants

        /// <summary>
        /// The time without further events before a file is handled.
        /// </summary>
        private static readonly TimeSpan QuietPeriod = TimeSpan.FromMilliseconds(300);

        #endregion

        #region constructors and destructors

        /// <summary>
        /// Initializes the watcher for the given folder and filter.
        /// </summary>
        public Watcher(string path, string filter = "*.*")
        {
            _watcher = new FileSystemWatcher(path, filter)
            {
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite,
                IncludeSubdirectories = true,
                InternalBufferSize = 64 * 1024
            };
            _watcher.Created += OnFileEvent;
            _watcher.Changed += OnFileEvent;
            _watcher.Renamed += OnFileEvent;
            _watcher.Deleted += OnFileEvent;
            _watcher.Error += (_, e) => Console.Error.WriteLine(e.GetException());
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
        /// Handles a file once after its events have settled.
        /// </summary>
        /// <param name="e">The full path of the changed file.</param>
        private void HandleFileChanged(FileSystemEventArgs e)
        {
            WatcherEventOccured?.Invoke(this, new WatcherEventArgs(e.FullPath, e.ChangeType));
            _queue.Writer.TryWrite(e.FullPath);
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

        /// <summary>
        /// Restarts the quiet period of the affected file.
        /// </summary>
        private void OnFileEvent(object sender, FileSystemEventArgs e)
        {
            var timer = _timers.GetOrAdd(e.FullPath, path => new Timer(_ => HandleFileChanged(e)));
            timer.Change(QuietPeriod, Timeout.InfiniteTimeSpan);
        }

        #endregion
    }
}
