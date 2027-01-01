namespace codingfreaks.htool.Helpers
{
    using Exceptions;

    /// <summary>
    /// Provides core logic methods.
    /// </summary>
    internal static class CoreLogic
    {
        #region methods

        /// <summary>
        /// TODO
        /// </summary>
        /// <param name="file"></param>
        public static void Run(FileInfo file)
        {
            Run([file]);
        }

        /// <summary>
        /// TODO
        /// </summary>
        /// <param name="files"></param>
        /// <exception cref="CircularReferenceException"></exception>
        public static void Run(FileInfo[] files)
        {
            var handled = new List<FileInfo>();
            foreach (var file in files)
            {
                if (handled.Contains(file))
                {
                    throw new CircularReferenceException(file);
                }
                handled.Add(file);
            }
        }

        #endregion
    }
}
