using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ManualPublishTool
{
    public sealed class ChangedFile : INotifyPropertyChanged
    {
        private bool _include = true;
        public string Path { get; set; }
        public string Status { get; set; }
        public string Type { get; set; }
        public string Artifact { get; set; }
        public string SourceCommit { get; set; }
        public string CommitDate { get; set; }
        public bool CanInclude { get; set; }
        public bool Include
        {
            get { return _include; }
            set { _include = value; OnPropertyChanged(); }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            var handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(name));
        }
    }
}
