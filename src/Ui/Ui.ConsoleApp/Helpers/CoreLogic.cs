namespace codingfreaks.htool.Helpers
{
    using System.Text.RegularExpressions;

    using Exceptions;

    using Models;

    /// <summary>
    /// Provides core logic methods.
    /// </summary>
    internal static partial class CoreLogic
    {
        #region methods

        /// <summary>
        /// TODO
        /// </summary>
        /// <param name="file"></param>
        /// <param name="settings"></param>
        public static async Task<bool> RunAsync(FileInfo file, DefaultSettings settings)
        {
            return await RunAsync([file], settings);
        }

        /// <summary>
        /// TODO
        /// </summary>
        /// <param name="files"></param>
        /// <param name="settings"></param>
        /// <exception cref="CircularReferenceException"></exception>
        public static async Task<bool> RunAsync(FileInfo[] files, DefaultSettings settings)
        {
            var filesToDelete = new List<FileInfo>();
            var resolved = FileDependencyResolver.Resolve(files);
            foreach (var file in resolved.Keys)
            {
                var result = await RenderAsync(file.FullName);
                var output = Path.Combine(settings.OutputPath, Path.GetRelativePath(settings.Path, file.FullName));
                var info = new FileInfo(output);
                if (!Directory.Exists(info.Directory!.FullName))
                {
                    // Lets ensure that the target directory exists
                    Directory.CreateDirectory(info.Directory.FullName);
                }
                await File.WriteAllTextAsync(output, result.Item1);
                filesToDelete.AddRange(result.Item2.Select(e => new FileInfo(Path.Combine(settings.OutputPath, e))));
            }
            // Lets delete the files which itself represent an include.
            foreach (var file in filesToDelete.Distinct())
            {
                if (file.Exists)
                {
                    file.Delete();
                }
            }
            return true;
        }

        /// <summary>
        /// Matches {{file.txt}}, allowing whitespace inside the braces.
        /// </summary>
        [GeneratedRegex(@"\{\{\s*(?<file>[^{}:\r\n]+?)\s*\}\}")]
        internal static partial Regex PlaceholderRegex();

        /// <summary>
        /// Renders the template, resolving placeholders relative to its folder.
        /// </summary>
        /// <param name="filePath">The path to the template file.</param>
        /// <returns>
        /// A tuple containing the content to render and a list of file paths which where found to be referenced by this
        /// file.
        /// </returns>
        private static async Task<(string, IEnumerable<string>)> RenderAsync(string filePath)
        {
            var fullPath = Path.GetFullPath(filePath);
            var folder = Path.GetDirectoryName(fullPath)!;
            var template = await File.ReadAllTextAsync(fullPath);
            var hits = PlaceholderRegex()
                .Matches(template)
                .Select(e => e.Groups[1].Value)
                .ToArray();
            return (PlaceholderRegex()
                .Replace(template, match => File.ReadAllText(Path.Combine(folder, match.Groups["file"].Value))), hits);
        }

        #endregion
    }
}
