namespace codingfreaks.htool.Models
{
    internal class WatcherEventArgs : EventArgs

    {
        #region constructors and destructors

        public WatcherEventArgs(string filename, WatcherChangeTypes eventType)
        {
            Filename = filename;
            EventType = eventType;
        }

        #endregion

        #region properties

        public string Filename { get; }

        public WatcherChangeTypes EventType { get; set; }

        #endregion
    }
}
