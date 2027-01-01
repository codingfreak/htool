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
        /// <param name="referenceFile">The file that was referenced.</param>
        public CircularReferenceException(FileInfo targetFile, FileInfo referenceFile)
        {
            TargetFile = targetFile;
            ReferenceFile = referenceFile;
        }

        #endregion

        #region properties

        /// <summary>
        /// The file that was going to be handled.
        /// </summary>
        public FileInfo TargetFile { get; }

        /// <summary>
        /// The file that was referenced.
        /// </summary>
        public FileInfo ReferenceFile { get; }

        #endregion
    }
}
