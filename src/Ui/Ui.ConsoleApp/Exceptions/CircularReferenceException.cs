namespace codingfreaks.htool.Exceptions
{
    /// <summary>
    /// TODO
    /// </summary>
    internal class CircularReferenceException : Exception
    {
        #region constructors and destructors

        /// <summary>
        /// Default constructor.
        /// </summary>
        /// <param name="targetFile">The file that was going to be handled.</param>
        public CircularReferenceException(FileInfo targetFile)
        {
            TargetFile = targetFile;
        }

        #endregion

        #region properties

        /// <summary>
        /// The file that was going to be handled.
        /// </summary>
        public FileInfo TargetFile { get; }

        #endregion
    }
}
