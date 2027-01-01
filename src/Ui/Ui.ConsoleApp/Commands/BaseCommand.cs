namespace codingfreaks.htool.Commands
{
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
            var path = settings.Path;
            if (!Path.IsPathFullyQualified(path))
            {
                path = Path.Combine(AppContext.BaseDirectory, path);
            }
            var directory = new DirectoryInfo(path);
            if (!directory.Exists)
            {
                var ex = new DirectoryNotFoundException(path);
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
                        CoreLogic.Run(files.ToArray());
                        if (settings.Watch)
                        {
                            using (var cts = new CancellationTokenSource())
                            {
                                using (var watcher = new Watcher(directory.FullName, settings.Pattern))
                                {
                                    var watchTask = watcher.RunAsync(
                                        file =>
                                        {
                                            AnsiConsole.MarkupLine($"Ready: [blue]{file}[/]");
                                            return Task.CompletedTask;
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

        #endregion
    }
}
