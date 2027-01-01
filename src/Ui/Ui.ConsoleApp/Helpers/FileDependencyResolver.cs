namespace codingfreaks.htool.Helpers
{
    /// <summary>
    /// Determines the dependencies between files using {{file}} placeholders.
    /// </summary>
    public sealed class FileDependencyResolver
    {
        #region member vars

        /// <summary>
        /// The paths currently being resolved, used to detect circular references.
        /// </summary>
        private readonly List<string> _currentPath = [];

        /// <summary>
        /// All files seen so far by their full path.
        /// </summary>
        private readonly Dictionary<string, FileInfo> _knownFiles;

        /// <summary>
        /// The already resolved dependencies by the full path of the file.
        /// </summary>
        private readonly Dictionary<string, FileInfo[]> _resolvedDependencies = new(PathComparer);

        #endregion

        #region constants

        /// <summary>
        /// Compares paths according to the conventions of the operating system.
        /// </summary>
        private static readonly StringComparer PathComparer = OperatingSystem.IsLinux()
            ? StringComparer.Ordinal
            : StringComparer.OrdinalIgnoreCase;

        #endregion

        #region constructors and destructors

        /// <summary>
        /// Initializes the resolver with the files to analyze.
        /// </summary>
        /// <param name="files">The files to analyze.</param>
        private FileDependencyResolver(FileInfo[] files)
        {
            _knownFiles = files.DistinctBy(file => file.FullName, PathComparer)
                .ToDictionary(file => file.FullName, PathComparer);
        }

        #endregion

        #region methods

        /// <summary>
        /// Builds a map of each file to all its direct and indirect dependencies.
        /// </summary>
        /// <param name="files">The files to analyze.</param>
        /// <returns>The files with their dependencies, innermost first.</returns>
        /// <exception cref="InvalidOperationException">Thrown on circular references.</exception>
        public static Dictionary<FileInfo, FileInfo[]> Resolve(FileInfo[] files)
        {
            var resolver = new FileDependencyResolver(files);
            return resolver._knownFiles.Values.ToArray()
                .ToDictionary(file => file, resolver.ResolveDependencies);
        }

        /// <summary>
        /// Retrieves the known instance for a path or registers a new one.
        /// </summary>
        /// <param name="path">The full path of the file.</param>
        /// <returns>The single instance representing the path.</returns>
        private FileInfo GetOrAddKnownFile(string path)
        {
            if (!_knownFiles.TryGetValue(path, out var file))
            {
                file = new FileInfo(path);
                _knownFiles[path] = file;
            }
            return file;
        }

        /// <summary>
        /// Recursively resolves all dependencies of a file.
        /// </summary>
        /// <param name="file">The file to analyze.</param>
        /// <returns>The dependencies, innermost first.</returns>
        /// <exception cref="InvalidOperationException">Thrown on circular references.</exception>
        private FileInfo[] ResolveDependencies(FileInfo file)
        {
            if (_resolvedDependencies.TryGetValue(file.FullName, out var cached))
            {
                return cached;
            }
            if (_currentPath.Contains(file.FullName, PathComparer))
            {
                throw new InvalidOperationException(
                    $"Circular reference: {string.Join(" -> ", _currentPath.Append(file.FullName))}");
            }
            _currentPath.Add(file.FullName);
            var dependencies = CoreLogic.PlaceholderRegex()
                .Matches(File.ReadAllText(file.FullName))
                .Select(match =>
                {
                    var refered = match.Groups["file"].Value;
                    return GetOrAddKnownFile(Path.Combine(file.DirectoryName!, match.Groups["file"].Value));
                })
                .Distinct()
                .SelectMany(dependency => ResolveDependencies(dependency)
                    .Append(dependency))
                .Distinct()
                .ToArray();
            _currentPath.RemoveAt(_currentPath.Count - 1);
            _resolvedDependencies[file.FullName] = dependencies;
            return dependencies;
        }

        #endregion
    }
}
