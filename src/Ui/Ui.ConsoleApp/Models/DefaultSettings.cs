namespace codingfreaks.htool.Models
{
    using System.ComponentModel;

    using Spectre.Console.Cli;

    /// <summary>
    /// The default settings for passing in information from the command line.
    /// </summary>
    public class DefaultSettings : CommandSettings
    {
        #region properties

        /// <summary>
        /// The path where to run the tool in.
        /// </summary>
        /// <remarks>
        /// Defaults to '.'.
        /// </remarks>
        [CommandArgument(0, "[PATH]")]
        [Description("The path where to run the tool in. Defaults to '.'.")]
        public string Path { get; set; } = ".";

        /// <summary>
        /// Indicates if we want to run the process and watch for changes.
        /// </summary>
        [CommandOption("-w|--watch")]
        [Description("If set, the process keeps running watching for changes in the file system.")]
        public bool Watch { get; set; } = false;

        /// <summary>
        /// The pattern to filter files for.
        /// </summary>
        /// <remarks>
        /// Defaults to '*.*'.
        /// </remarks>
        [CommandArgument(1, "[PATTERN]")]
        [Description("The pattern to filter files for.. Defaults to '*.*'.")]
        public string Pattern { get; set; } = "*.*";

        /// <summary>
        /// The path where to put the results to.
        /// </summary>
        /// <remarks>
        /// Defaults to './dist'.
        /// </remarks>
        [CommandArgument(2, "[OUTPUT]")]
        [Description("The path where to put the results to. Defaults to './dist'.")]
        public string OutputPath { get; set; } = "./dist";

        #endregion
    }
}
