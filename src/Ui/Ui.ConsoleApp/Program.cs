using System.Reflection;
using System.Text;

using codingfreaks.htool.Commands;

using Spectre.Console.Cli;

var version = Assembly.GetExecutingAssembly()
    .GetName()
    .Version?.ToString(3);
Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;
var app = new CommandApp();
app.Configure(config =>
{
    if (!string.IsNullOrEmpty(version))
    {
        config.SetApplicationVersion(version);
    }
    config.SetApplicationName("htool");
    config.AddCommand<BaseCommand>("run")
        .WithDescription("Merges file contents in the given directory using replacements.")
        .WithExample("run", ".")
        .WithExample("run", ".", "*.*")
        .WithExample("run", ".", "*.html", "./dist")
        .WithExample("run", ".", "-w");
});
var result = await app.RunAsync(args);
return result;
