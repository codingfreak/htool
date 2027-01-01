namespace codingfreaks.htool.Commands
{
    using Exceptions;

    using Helpers;

    using Models;

    using Spectre.Console;
    using Spectre.Console.Cli;

    /// <summary>
    /// The command to execute.
    /// </summary>
    public class BaseCommand : AsyncCommand<DefaultSettings>
    {
        #region methods

        /// <inheritdoc />
        public override async Task<int> ExecuteAsync(
            CommandContext context,
            DefaultSettings settings,
            CancellationToken cancellationToken)
        {
            if (!Path.IsPathFullyQualified(settings.Path))
            {
                settings.Path = new DirectoryInfo(Path.Combine(AppContext.BaseDirectory, settings.Path)).FullName;
            }
            if (!Path.IsPathFullyQualified(settings.OutputPath))
            {
                settings.OutputPath = new DirectoryInfo(Path.Combine(AppContext.BaseDirectory, settings.OutputPath))
                    .FullName;
            }
            var directory = new DirectoryInfo(settings.Path);
            if (!directory.Exists)
            {
                var ex = new DirectoryNotFoundException(settings.Path);
                AnsiConsole.WriteException(ex);
                return -1;
            }
            var success = false;
            AnsiConsole.MarkupLine($"Running in [blue]{directory.FullName}[/]...");
            await AnsiConsole.Status()
                .StartAsync(
                    "Collecting files...",
                    async ctx =>
                    {
                        // collect files
                        ctx.Spinner(Spinner.Known.Default);
                        var files = directory.EnumerateFiles(settings.Pattern)
                            .ToList();
                        AnsiConsole.MarkupLine($"Found [blue]{files.Count}[/] files.");
                        await HandleFiles(settings, files);
                        if (settings.Watch)
                        {
                            using (var cts = new CancellationTokenSource())
                            {
                                using (var watcher = new Watcher(directory.FullName, settings.Pattern))
                                {
                                    watcher.WatcherEventOccured += (_, e) =>
                                    {
                                        AnsiConsole.MarkupLine($"File [blue]{e.Filename}[/] was [blue]{e.EventType}[/].");
                                    };
                                    var watchTask = watcher.RunAsync(
                                        async _ =>
                                        {
                                            await HandleFiles(settings, files);
                                        },
                                        cts.Token);
                                    AnsiConsole.MarkupLine("Watching. Press ESC to exit.");
                                    while (!watchTask.IsCompleted)
                                    {
                                        if (Console.KeyAvailable && Console.ReadKey(true)
                                                .Key == ConsoleKey.Escape)
                                        {
                                            await cts.CancelAsync();
                                            break;
                                        }
                                        await Task.Delay(100, cts.Token);
                                    }
                                    try
                                    {
                                        await watchTask;
                                        success = true;
                                    }
                                    catch (OperationCanceledException)
                                    {
                                        // Expected on ESC
                                    }
                                }
                            }
                        }
                    });
            return success ? 0 : 1;
        }

        private static async Task HandleFiles(DefaultSettings settings, List<FileInfo> files)
        {
            try
            {
                await CoreLogic.RunAsync(files.ToArray(), settings);
            }
            catch (CircularReferenceException ex)
            {
                AnsiConsole.MarkupLine(
                    $"File [red]{ex.TargetFile}[/] has circular dependeny on [red]{ex.ReferenceFile}[/]");
            }
            catch (FileNotFoundException ex)
            {
                AnsiConsole.MarkupLine($"File [red]{ex.FileName}[/] was not found.");
            }
            catch (DirectoryNotFoundException ex)
            {
                AnsiConsole.MarkupLine($"Error [red]{ex.Message}[/]");
            }
        }

        #endregion
    }
}
