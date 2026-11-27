using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using FolderBrowserDialog = System.Windows.Forms.FolderBrowserDialog;

namespace ManualPublishTool
{
    public partial class MainWindow : Window
    {
        private readonly PublishService _publishService = new PublishService();
        private readonly ObservableCollection<ChangedFile> _files = new ObservableCollection<ChangedFile>();
        private string _projectRoot;
        private string _lastScanKey;
        private PublishService.ChangeSet _changeSet;
        private bool _busy;

        public MainWindow()
        {
            InitializeComponent();
            ChangedFilesGrid.ItemsSource = _files;
            FromDatePicker.SelectedDate = DateTime.Today.AddDays(-7);
            ToDatePicker.SelectedDate = DateTime.Today;
            OutputPath.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "NSPPublishPackages");
            _projectRoot = PublishService.FindProjectRoot(AppDomain.CurrentDomain.BaseDirectory);
            UpdateProjectLabel();
            EnvironmentLabel.Text = ".NET Framework 4.8\nMSBuild is checked when building.";
            Loaded += async (sender, args) => await RefreshFilesAsync();
        }

        private async void SourceMode_Changed(object sender, RoutedEventArgs e)
        {
            if (!IsLoaded) return;
            var dateRange = DateRangeRadio.IsChecked == true;
            FromDatePicker.IsEnabled = dateRange;
            ToDatePicker.IsEnabled = dateRange;
            await RefreshFilesAsync();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            await RefreshFilesAsync();
        }

        private async void Refresh_Click(object sender, RoutedEventArgs e)
        {
            await RefreshFilesAsync();
        }

        private async Task RefreshFilesAsync()
        {
            if (_busy) return;
            var isDateRange = DateRangeRadio.IsChecked == true;
            if (isDateRange && (!FromDatePicker.SelectedDate.HasValue || !ToDatePicker.SelectedDate.HasValue))
            {
                _changeSet = null;
                BuildStatus.Text = "Choose both dates, then refresh the file list.";
                PackageName.Text = "Commits in the selected inclusive date range will be listed.";
                return;
            }
            if (String.IsNullOrWhiteSpace(_projectRoot) || !File.Exists(Path.Combine(_projectRoot, "NSP.sln")))
            {
                _files.Clear();
                BuildStatus.Text = "Choose the Web folder that contains NSP.sln.";
                return;
            }
            SetBusy(true, "Scanning Git changes…");
            try
            {
                var rangeStart = FromDatePicker.SelectedDate;
                var rangeEnd = ToDatePicker.SelectedDate;
                var scanKey = isDateRange
                    ? "range:" + rangeStart.Value.ToString("yyyyMMdd") + ":" + rangeEnd.Value.ToString("yyyyMMdd")
                    : "working-tree";
                var previous = String.Equals(scanKey, _lastScanKey, StringComparison.Ordinal)
                    ? _files.ToDictionary(x => x.Path, x => x.Include, StringComparer.OrdinalIgnoreCase)
                    : new System.Collections.Generic.Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
                var result = await Task.Run(() => _publishService.ReadChanges(_projectRoot, isDateRange, rangeStart, rangeEnd));
                _changeSet = result;
                _lastScanKey = scanKey;
                _files.Clear();
                foreach (var file in result.Files.OrderBy(x => x.Artifact == "—").ThenBy(x => x.Path, StringComparer.OrdinalIgnoreCase))
                {
                    bool include;
                    if (previous.TryGetValue(file.Path, out include)) file.Include = file.Include && include;
                    _files.Add(file);
                }
                FileCount.Text = _files.Count + (_files.Count == 1 ? " FILE" : " FILES");
                RepositoryLabel.Text = "Branch · " + result.Branch;
                BuildStatus.Text = _files.Count == 0 ? "No commits or changed files found for this source." : _files.Count(x => x.Include) + " unique publishable file(s) ready for review.";
                PackageSummary.Text = _files.Count(x => x.Include) + " selected source file(s)";
                PackageName.Text = isDateRange
                    ? (String.IsNullOrEmpty(result.Revision) ? "No commit found in this date range" : "Build snapshot " + result.Revision.Substring(0, Math.Min(12, result.Revision.Length)))
                    : "Working tree against HEAD " + result.Revision.Substring(0, Math.Min(12, result.Revision.Length));
            }
            catch (Exception ex)
            {
                _changeSet = null;
                _lastScanKey = null;
                _files.Clear();
                FileCount.Text = "0 FILES";
                BuildStatus.Text = "Could not scan Git changes.";
                ShowError("Git scan failed", ex.Message);
            }
            finally { SetBusy(false, null); }
        }

        private async void Build_Click(object sender, RoutedEventArgs e)
        {
            ChangedFilesGrid.CommitEdit();
            ChangedFilesGrid.CommitEdit(System.Windows.Controls.DataGridEditingUnit.Row, true);
            await RefreshFilesAsync();
            if (_changeSet == null)
            {
                return;
            }
            var selected = _files.Where(x => x.Include).ToList();
            if (selected.Count == 0)
            {
                ShowError("Nothing selected", "Select at least one publishable change in the file list.");
                return;
            }
            var destination = OutputPath.Text;
            SetBusy(true, "Building Release package… This can take several minutes.");
            try
            {
                var result = await Task.Run(() => _publishService.BuildPackage(_changeSet, selected, destination));
                BuildStatus.Text = "Package created successfully.";
                PackageSummary.Text = result.FilesCopied + " unique publish artifact(s)";
                PackageName.Text = result.OutputDirectory;
                var normalizationMessage = result.Warnings.Count == 0 ? String.Empty : "\n\nBuild adjustments:\n- " + String.Join("\n- ", result.Warnings);
                MessageBox.Show(this, "Package created successfully.\n\n" + result.OutputDirectory + "\n\nSee publish-manifest.txt for the source revision and included files." + normalizationMessage, "Package ready", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                BuildStatus.Text = "Package build failed.";
                ShowError("Build failed", ex.Message);
            }
            finally { SetBusy(false, null); }
        }

        private async void BrowseProject_Click(object sender, RoutedEventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Select the Web project folder containing NSP.sln";
                dialog.SelectedPath = _projectRoot ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;
                if (!File.Exists(Path.Combine(dialog.SelectedPath, "NSP.sln")))
                {
                    ShowError("Invalid project folder", "The selected folder must contain NSP.sln.");
                    return;
                }
                _projectRoot = dialog.SelectedPath;
                _lastScanKey = null;
                UpdateProjectLabel();
                await RefreshFilesAsync();
            }
        }

        private void BrowseOutput_Click(object sender, RoutedEventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Choose a parent folder for the generated package";
                dialog.SelectedPath = Directory.Exists(OutputPath.Text) ? OutputPath.Text : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK) OutputPath.Text = dialog.SelectedPath;
            }
        }

        private void UpdateProjectLabel()
        {
            ProjectLabel.Text = String.IsNullOrEmpty(_projectRoot) ? "Project folder not found" : _projectRoot;
        }

        private void SetBusy(bool busy, string status)
        {
            _busy = busy;
            BuildButton.IsEnabled = !busy;
            if (status != null) BuildStatus.Text = status;
        }

        private void ShowError(string title, string message)
        {
            System.Windows.MessageBox.Show(this, message, title, MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
