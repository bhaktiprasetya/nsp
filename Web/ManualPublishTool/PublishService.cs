using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace ManualPublishTool
{
    public sealed class PublishService
    {
        public sealed class ChangeSet
        {
            public string RepositoryRoot;
            public string ProjectRoot;
            public string ProjectPrefix;
            public string Branch;
            public string Revision;
            public bool IsDateRange;
            public DateTime? RangeStart;
            public DateTime? RangeEnd;
            public List<ChangedFile> Files = new List<ChangedFile>();
        }

        public sealed class BuildResult
        {
            public string OutputDirectory;
            public string Revision;
            public int FilesCopied;
            public string ManifestPath;
            public List<string> Warnings = new List<string>();
        }

        public static string FindProjectRoot(string start)
        {
            var dir = new DirectoryInfo(start);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "NSP.sln"))) return dir.FullName;
                dir = dir.Parent;
            }
            return null;
        }

        private sealed class CommitInfo
        {
            public string Hash;
            public long Timestamp;
            public string Parents;
        }

        private sealed class FileVersion
        {
            public string Path;
            public string Status;
            public string Commit;
            public long Timestamp;
        }

        public ChangeSet ReadChanges(string projectRoot, bool dateRangeMode, DateTime? rangeStart, DateTime? rangeEnd)
        {
            var repo = RunGit(projectRoot, "rev-parse --show-toplevel").Trim();
            if (repo.Length == 0) throw new InvalidOperationException("Git repository root could not be determined.");
            var prefix = RelativePath(repo, projectRoot).Replace('\\', '/').Trim('/');
            var branch = RunGit(repo, "rev-parse --abbrev-ref HEAD").Trim();
            var set = new ChangeSet { RepositoryRoot = repo, ProjectRoot = projectRoot, ProjectPrefix = prefix, Branch = branch, IsDateRange = dateRangeMode, RangeStart = rangeStart, RangeEnd = rangeEnd };
            List<Tuple<string, string>> entries;
            List<string> contentIncludes;
            if (dateRangeMode)
            {
                if (!rangeStart.HasValue || !rangeEnd.HasValue) throw new InvalidOperationException("Choose both the start and end dates.");
                if (rangeStart.Value.Date > rangeEnd.Value.Date) throw new InvalidOperationException("The start date must be on or before the end date.");
                var startEpoch = LocalDateToUnix(rangeStart.Value.Date);
                if (rangeEnd.Value.Date == DateTime.MaxValue.Date) throw new InvalidOperationException("The end date is outside the supported range.");
                var endExclusive = LocalDateToUnix(rangeEnd.Value.Date.AddDays(1));
                var commits = ReadCommits(repo, startEpoch, endExclusive);
                if (commits.Count == 0) return set;
                var latestByPath = new Dictionary<string, FileVersion>(StringComparer.OrdinalIgnoreCase);
                var snapshot = commits[0]; // git log is first-parent, newest branch commit first.
                var projectGitPath = (String.IsNullOrEmpty(prefix) ? String.Empty : prefix + "/") + "NSP/NSP.csproj";
                contentIncludes = ReadContentIncludesXml(RunGit(repo, "show " + Q(snapshot.Hash + ":" + projectGitPath)));
                foreach (var commit in commits)
                {
                    var parents = commit.Parents.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    var output = parents.Length > 0
                        ? RunGit(repo, "diff --name-status -z -M " + Q(parents[0]) + " " + Q(commit.Hash))
                        : RunGit(repo, "diff-tree --root --no-commit-id --name-status -r -z -M " + Q(commit.Hash));
                    foreach (var change in ParseNameStatus(output))
                    {
                        var path = ToProjectPath(change.Item2, prefix);
                        if (path == null || path.StartsWith("ManualPublishTool/", StringComparison.OrdinalIgnoreCase)) continue;
                        if (!latestByPath.ContainsKey(path))
                            latestByPath[path] = new FileVersion { Path = path, Status = change.Item1, Commit = commit.Hash, Timestamp = commit.Timestamp };
                    }
                }
                set.Revision = snapshot.Hash;
                foreach (var version in latestByPath.Values.OrderBy(x => MapArtifact(x.Path, contentIncludes) == null).ThenBy(x => x.Path, StringComparer.OrdinalIgnoreCase))
                {
                    var artifact = MapArtifact(version.Path, contentIncludes);
                    var deleted = version.Status.IndexOf('D') >= 0;
                    set.Files.Add(new ChangedFile
                    {
                        Path = version.Path,
                        Status = version.Status,
                        Type = artifact == null ? "Not in web publish" : "Publish file",
                        Artifact = artifact ?? "—",
                        SourceCommit = ShortCommit(version.Commit),
                        CommitDate = FromUnix(version.Timestamp).ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
                        CanInclude = artifact != null && !deleted,
                        Include = artifact != null && !deleted
                    });
                }
                return set;
            }
            else
            {
                set.Revision = RunGit(repo, "rev-parse HEAD").Trim();
                entries = ParseStatus(RunGit(repo, "status --porcelain=v1 -z --untracked-files=all"));
                contentIncludes = ReadContentIncludesFile(Path.Combine(projectRoot, "NSP", "NSP.csproj"));
            }

            foreach (var entry in entries)
            {
                var path = entry.Item2.Replace('\\', '/');
                if (prefix.Length > 0)
                {
                    if (!path.StartsWith(prefix + "/", StringComparison.OrdinalIgnoreCase)) continue;
                    path = path.Substring(prefix.Length + 1);
                }
                if (path.Length == 0) continue;
                if (path.StartsWith("ManualPublishTool/", StringComparison.OrdinalIgnoreCase)) continue;
                var artifact = MapArtifact(path, contentIncludes);
                var deleted = entry.Item1.IndexOf('D') >= 0;
                set.Files.Add(new ChangedFile
                {
                    Path = path,
                    Status = entry.Item1,
                    Type = artifact == null ? "Not in web publish" : "Publish file",
                    Artifact = artifact ?? "—",
                    SourceCommit = "working tree",
                    CommitDate = String.Empty,
                    CanInclude = artifact != null && !deleted,
                    Include = artifact != null && !deleted
                });
            }
            return set;
        }

        public BuildResult BuildPackage(ChangeSet set, IEnumerable<ChangedFile> selection, string output)
        {
            if (set == null) throw new ArgumentNullException("set");
            var selected = selection.Where(x => x.Include && x.CanInclude && x.Artifact != "—").ToList();
            if (selected.Count == 0) throw new InvalidOperationException("Select at least one changed file that belongs to the web publish output.");
            if (String.IsNullOrWhiteSpace(output)) throw new InvalidOperationException("Choose an output folder.");
            output = Path.GetFullPath(output.Trim());
            if (IsInside(output, set.RepositoryRoot) || IsInside(set.RepositoryRoot, output))
                throw new InvalidOperationException("Choose an output folder outside the Git repository.");
            var packageFolder = Path.Combine(output, "NSP-patch-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") + "-" + Guid.NewGuid().ToString("N").Substring(0, 4));

            var work = Path.Combine(Path.GetTempPath(), "NSPPublishStudio", Guid.NewGuid().ToString("N"));
            var source = Path.Combine(work, "source");
            var publish = Path.Combine(work, "publish");
            var stage = packageFolder + ".tmp-" + Guid.NewGuid().ToString("N");
            Directory.CreateDirectory(source);
            Directory.CreateDirectory(publish);
            try
            {
                PrepareSource(set, source);
                var msbuild = LocateMSBuild();
                var webToolsPath = LocateWebTools(msbuild, out var visualStudioVersion);
                var webToolsProperties = " /p:VisualStudioVersion=" + visualStudioVersion + " /p:VSToolsPath=" + Q(webToolsPath);
                var solution = Path.Combine(source, "NSP.sln");
                var project = Path.Combine(source, "NSP", "NSP.csproj");
                ValidateCompileInputs(project, selected);
                var buildWarnings = NormalizeBuildProject(project);
                EnsurePackages(source, solution);
                Run(msbuild, Q(solution) + " /t:Rebuild /p:Configuration=Release" + webToolsProperties + " /nologo /verbosity:minimal", source);
                RemoveMissingContentItems(project, buildWarnings);
                Run(msbuild, Q(project) + " /t:Package /p:Configuration=Release /p:PackageLocation=" + Q(Path.Combine(publish, "NSP.zip")) + webToolsProperties + " /nologo /verbosity:minimal", source);
                var packageTmp = Path.Combine(source, "NSP", "obj", "Release", "Package", "PackageTmp");
                if (!Directory.Exists(packageTmp)) throw new InvalidOperationException("MSBuild finished but did not produce the expected PackageTmp publish folder.");

                Directory.CreateDirectory(stage);
                var copied = new List<string>();
                foreach (var artifact in selected.Select(x => x.Artifact.Replace('/', Path.DirectorySeparatorChar)).Distinct(StringComparer.OrdinalIgnoreCase))
                {
                    var from = Path.GetFullPath(Path.Combine(packageTmp, artifact));
                    if (!IsInside(from, packageTmp)) throw new InvalidOperationException("Invalid publish path: " + artifact);
                    if (!File.Exists(from)) throw new InvalidOperationException("Publish output is missing for " + String.Join(", ", selected.Where(x => String.Equals(x.Artifact, artifact.Replace('\\', '/'), StringComparison.OrdinalIgnoreCase)).Select(x => x.Path)) + ": " + artifact);
                    var to = Path.GetFullPath(Path.Combine(stage, artifact));
                    if (!IsInside(to, stage)) throw new InvalidOperationException("Invalid output path: " + artifact);
                    Directory.CreateDirectory(Path.GetDirectoryName(to));
                    File.Copy(from, to, true);
                    copied.Add(artifact.Replace('\\', '/'));
                }

                var manifest = new StringBuilder();
                manifest.AppendLine("NSP partial publish package");
                manifest.AppendLine("Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss zzz"));
                manifest.AppendLine("Source revision: " + set.Revision);
                manifest.AppendLine("Branch: " + set.Branch);
                manifest.AppendLine("Source mode: " + (set.IsDateRange ? "commits in date range" : "local working tree changes against HEAD"));
                if (set.IsDateRange)
                {
                    manifest.AppendLine("Date range (local dates, inclusive): " + set.RangeStart.Value.ToString("yyyy-MM-dd") + " through " + set.RangeEnd.Value.ToString("yyyy-MM-dd"));
                    manifest.AppendLine("Build snapshot commit: " + set.Revision);
                manifest.AppendLine("Repeated paths use the latest first-parent commit within the range.");
                }
                if (buildWarnings.Count > 0)
                {
                    manifest.AppendLine("Build-only project normalizations:");
                    foreach (var warning in buildWarnings) manifest.AppendLine("  " + warning);
                }
                manifest.AppendLine("Included artifacts:");
                foreach (var path in copied) manifest.AppendLine("  " + path);
                manifest.AppendLine("Changed source files (including excluded and deleted files):");
                var includedArtifacts = new HashSet<string>(copied, StringComparer.OrdinalIgnoreCase);
                foreach (var file in set.Files) manifest.AppendLine("  " + file.Status + "  " + file.Path + " => " + file.Artifact + " @ " + file.SourceCommit + (String.IsNullOrEmpty(file.CommitDate) ? String.Empty : " (" + file.CommitDate + ")") + (includedArtifacts.Contains(file.Artifact) ? " [artifact included]" : " [not included]"));
                var manifestPath = Path.Combine(stage, "publish-manifest.txt");
                File.WriteAllText(manifestPath, manifest.ToString(), new UTF8Encoding(false));
                Directory.CreateDirectory(output);
                Directory.Move(stage, packageFolder);
                return new BuildResult { OutputDirectory = packageFolder, Revision = set.Revision, FilesCopied = copied.Count, ManifestPath = Path.Combine(packageFolder, "publish-manifest.txt"), Warnings = buildWarnings };
            }
            finally
            {
                try { if (Directory.Exists(work)) Directory.Delete(work, true); } catch { }
                try { if (Directory.Exists(stage)) Directory.Delete(stage, true); } catch { }
            }
        }

        private static void PrepareSource(ChangeSet set, string destination)
        {
            if (!set.IsDateRange)
            {
                CopyTree(set.ProjectRoot, destination, new[] { ".git", ".vs", "bin", "obj", "ManualPublishTool", ".dotnet-cli" });
                return;
            }
            var zip = Path.Combine(Path.GetDirectoryName(destination), "source.zip");
            var pathspec = String.IsNullOrEmpty(set.ProjectPrefix) ? "" : " -- " + Q(set.ProjectPrefix);
            Run("git", "-C " + Q(set.RepositoryRoot) + " archive --format=zip --output=" + Q(zip) + " " + Q(set.Revision) + pathspec, set.RepositoryRoot);
            ZipFile.ExtractToDirectory(zip, destination);
            var projectRoot = Path.Combine(destination, set.ProjectPrefix.Replace('/', Path.DirectorySeparatorChar));
            if (!String.Equals(projectRoot, destination, StringComparison.OrdinalIgnoreCase))
            {
                var entries = Directory.GetFileSystemEntries(projectRoot);
                foreach (var entry in entries)
                {
                    var target = Path.Combine(destination, Path.GetFileName(entry));
                    if (Directory.Exists(entry)) Directory.Move(entry, target); else File.Move(entry, target);
                }
                Directory.Delete(projectRoot, true);
            }
            var packages = Path.Combine(set.ProjectRoot, "packages");
            if (Directory.Exists(packages)) CopyTree(packages, Path.Combine(destination, "packages"), new string[0]);
        }

        private static string MapArtifact(string path, IEnumerable<string> contentIncludes)
        {
            var normalized = path.Replace('\\', '/');
            if (!normalized.StartsWith("NSP/", StringComparison.OrdinalIgnoreCase)) return null;
            normalized = normalized.Substring(4);
            if (normalized.EndsWith(".cs", StringComparison.OrdinalIgnoreCase) || normalized.EndsWith(".resx", StringComparison.OrdinalIgnoreCase)) return "bin/NSP.dll";
            if (normalized.Equals("NSP.csproj", StringComparison.OrdinalIgnoreCase)) return null;
            if (normalized.Equals("Web.Release.config", StringComparison.OrdinalIgnoreCase)) return "Web.config";
            if (normalized.Equals("Web.Debug.config", StringComparison.OrdinalIgnoreCase)) return null;
            var projectPath = normalized.Replace('/', '\\');
            return contentIncludes.Any(include => IncludeMatches(include, projectPath)) ? normalized : null;
        }

        private static List<string> ReadContentIncludesFile(string project)
        {
            var document = new XmlDocument();
            document.Load(project);
            return GetContentIncludes(document);
        }

        private static List<string> ReadContentIncludesXml(string xml)
        {
            var document = new XmlDocument();
            document.LoadXml(xml);
            return GetContentIncludes(document);
        }

        private static List<string> GetContentIncludes(XmlDocument document)
        {
            return document.SelectNodes("//*[local-name()='Content'][@Include]")
                .Cast<XmlNode>()
                .SelectMany(node => node.Attributes["Include"].Value.Split(';'))
                .Select(include => include.Trim())
                .Where(include => include.Length > 0)
                .ToList();
        }

        private static List<Tuple<string, string>> ParseStatus(string data)
        {
            var tokens = data.Split(new[] { '\0' }, StringSplitOptions.RemoveEmptyEntries);
            var result = new List<Tuple<string, string>>();
            for (int i = 0; i < tokens.Length; i++)
            {
                var row = tokens[i];
                if (row.Length < 4) continue;
                var status = row.Substring(0, 2).Trim();
                var path = row.Substring(3);
                if (status == "") continue;
                if (status.Contains("R") || status.Contains("C"))
                {
                    if (i + 1 < tokens.Length) i++;
                }
                result.Add(Tuple.Create(status.Length == 0 ? "M" : status, path));
            }
            return result;
        }

        private static List<Tuple<string, string>> ParseNameStatus(string data)
        {
            var tokens = data.Split(new[] { '\0' }, StringSplitOptions.RemoveEmptyEntries);
            var result = new List<Tuple<string, string>>();
            for (int i = 0; i < tokens.Length;)
            {
                var status = tokens[i++];
                if (i >= tokens.Length) break;
                if (status.StartsWith("R", StringComparison.Ordinal) || status.StartsWith("C", StringComparison.Ordinal))
                {
                    i++; // old path; the publish artifact follows the destination path.
                    if (i < tokens.Length) result.Add(Tuple.Create(status.Substring(0, 1), tokens[i++]));
                }
                else result.Add(Tuple.Create(status.Substring(0, 1), tokens[i++]));
            }
            return result;
        }

        private static List<CommitInfo> ReadCommits(string repository, long startEpoch, long endExclusive)
        {
            var output = RunGit(repository, "log --first-parent --topo-order --format=%H%x09%ct%x09%P HEAD");
            var result = new List<CommitInfo>();
            foreach (var rawLine in output.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var fields = rawLine.TrimEnd('\r').Split('\t');
                long timestamp;
                if (fields.Length < 2 || !Int64.TryParse(fields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out timestamp)) continue;
                if (timestamp < startEpoch || timestamp >= endExclusive) continue;
                result.Add(new CommitInfo { Hash = fields[0], Timestamp = timestamp, Parents = fields.Length > 2 ? fields[2] : String.Empty });
            }
            return result;
        }

        private static string ToProjectPath(string repositoryPath, string projectPrefix)
        {
            var path = repositoryPath.Replace('\\', '/');
            if (projectPrefix.Length == 0) return path;
            if (!path.StartsWith(projectPrefix + "/", StringComparison.OrdinalIgnoreCase)) return null;
            return path.Substring(projectPrefix.Length + 1);
        }

        private static long LocalDateToUnix(DateTime date)
        {
            var localDate = DateTime.SpecifyKind(date.Date, DateTimeKind.Unspecified);
            return new DateTimeOffset(localDate, TimeZoneInfo.Local.GetUtcOffset(localDate)).ToUnixTimeSeconds();
        }

        private static DateTimeOffset FromUnix(long timestamp)
        {
            return new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero).AddSeconds(timestamp);
        }

        private static string ShortCommit(string commit)
        {
            return String.IsNullOrEmpty(commit) ? String.Empty : commit.Substring(0, Math.Min(12, commit.Length));
        }

        private static string LocateMSBuild()
        {
            var candidates = new List<string>();
            var pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            var pf86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
            foreach (var root in new[] { pf, pf86 })
                foreach (var edition in new[] { "BuildTools", "Community", "Professional", "Enterprise", "Preview" })
                    foreach (var year in new[] { "18", "2026", "2022", "2019", "2017" })
                    {
                        candidates.Add(Path.Combine(root, "Microsoft Visual Studio", year, edition, "MSBuild", "Current", "Bin", "MSBuild.exe"));
                        candidates.Add(Path.Combine(root, "Microsoft Visual Studio", year, edition, "MSBuild", "15.0", "Bin", "MSBuild.exe"));
                    }
            candidates.Add(Path.Combine(pf86, "MSBuild", "14.0", "Bin", "MSBuild.exe"));
            var found = candidates.FirstOrDefault(File.Exists);
            if (found == null) throw new InvalidOperationException("MSBuild was not found. Install Visual Studio Build Tools with the ASP.NET and web development build tools.");
            return found;
        }

        private static string LocateWebTools(string msbuild, out string version)
        {
            var current = new DirectoryInfo(Path.GetDirectoryName(msbuild));
            while (current != null)
            {
                var visualStudioRoot = Path.Combine(current.FullName, "Microsoft", "VisualStudio");
                if (Directory.Exists(visualStudioRoot))
                {
                    foreach (var versionDirectory in Directory.GetDirectories(visualStudioRoot, "v*", SearchOption.TopDirectoryOnly).OrderByDescending(x => x, StringComparer.OrdinalIgnoreCase))
                    {
                        var target = Path.Combine(versionDirectory, "WebApplications", "Microsoft.WebApplication.targets");
                        if (!File.Exists(target)) continue;
                        version = Path.GetFileName(versionDirectory).Substring(1);
                        return versionDirectory;
                    }
                }
                current = current.Parent;
            }
            throw new InvalidOperationException("Visual Studio Web Application build targets were not found beside MSBuild. Install the ASP.NET/web build tools workload.");
        }

        private static void EnsurePackages(string source, string solution)
        {
            var packagesConfig = Path.Combine(source, "NSP", "packages.config");
            if (!File.Exists(packagesConfig)) return;
            var packagesRoot = Path.Combine(source, "packages");
            var document = new XmlDocument();
            document.Load(packagesConfig);
            var missing = document.SelectNodes("/packages/package")
                .Cast<XmlNode>()
                .Where(node => !Directory.Exists(Path.Combine(packagesRoot, node.Attributes["id"].Value + "." + node.Attributes["version"].Value)))
                .ToList();
            if (missing.Count == 0) return;
            var nuget = Environment.GetEnvironmentVariable("NUGET_PATH");
            if (String.IsNullOrWhiteSpace(nuget) || !File.Exists(nuget)) nuget = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "NuGet", "nuget.exe");
            if (!File.Exists(nuget)) nuget = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "nuget.exe");
            if (!File.Exists(nuget)) throw new InvalidOperationException("Some NuGet packages are missing and nuget.exe was not found. Restore the packages folder or set the NUGET_PATH environment variable.");
            Run(nuget, "restore " + Q(solution) + " -NonInteractive", source);
            var stillMissing = missing.Where(node => !Directory.Exists(Path.Combine(packagesRoot, node.Attributes["id"].Value + "." + node.Attributes["version"].Value))).ToList();
            if (stillMissing.Count > 0) throw new InvalidOperationException("NuGet restore completed but required packages are still missing: " + String.Join(", ", stillMissing.Select(node => node.Attributes["id"].Value + " " + node.Attributes["version"].Value)));
        }

        private static void ValidateCompileInputs(string project, IEnumerable<ChangedFile> selected)
        {
            var document = new XmlDocument();
            document.Load(project);
            foreach (var file in selected.Where(x => x.Path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase) || x.Path.EndsWith(".resx", StringComparison.OrdinalIgnoreCase)))
            {
                var itemName = file.Path.EndsWith(".resx", StringComparison.OrdinalIgnoreCase) ? "EmbeddedResource" : "Compile";
                var nodes = document.SelectNodes("//*[local-name()='" + itemName + "']/@Include");
                var relative = file.Path.StartsWith("NSP/", StringComparison.OrdinalIgnoreCase) ? file.Path.Substring(4) : file.Path;
                relative = relative.Replace('/', '\\');
                var matched = nodes.Cast<XmlNode>().Any(node => IncludeMatches(node.Value, relative));
                if (!matched)
                    throw new InvalidOperationException("The changed source file is not included by NSP.csproj and would not be compiled into the publish output: " + file.Path);
            }
        }

        private static List<string> NormalizeBuildProject(string project)
        {
            var warnings = new List<string>();
            var document = new XmlDocument();
            document.PreserveWhitespace = true;
            document.Load(project);
            var seenImports = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var imports = document.SelectNodes("//*[local-name()='Import']");
            foreach (XmlNode import in imports)
            {
                var projectAttribute = import.Attributes == null ? null : import.Attributes["Project"];
                if (projectAttribute == null) continue;
                if (!seenImports.Add(projectAttribute.Value.Trim()))
                {
                    import.ParentNode.RemoveChild(import);
                    warnings.Add("Removed duplicate MSBuild import from temporary build copy: " + projectAttribute.Value);
                }
            }
            if (warnings.Count > 0) document.Save(project);
            return warnings;
        }

        private static void RemoveMissingContentItems(string project, List<string> warnings)
        {
            var projectDirectory = Path.GetDirectoryName(project);
            var document = new XmlDocument();
            document.PreserveWhitespace = true;
            document.Load(project);
            var contentItems = document.SelectNodes("//*[local-name()='Content'][@Include]");
            var removed = false;
            foreach (XmlNode item in contentItems)
            {
                var includeAttribute = item.Attributes["Include"];
                var include = includeAttribute.Value.Trim();
                if (include.Length == 0 || include.Contains(";") || include.Contains("*") || include.Contains("?") || include.Contains("$(")) continue;
                string fullPath;
                try { fullPath = Path.GetFullPath(Path.Combine(projectDirectory, include.Replace('\\', Path.DirectorySeparatorChar))); }
                catch { continue; }
                if (File.Exists(fullPath)) continue;
                item.ParentNode.RemoveChild(item);
                warnings.Add("Skipped missing Content item in temporary build copy: " + include);
                removed = true;
            }
            if (removed) document.Save(project);
        }

        private static bool IncludeMatches(string include, string relative)
        {
            foreach (var item in include.Split(';'))
            {
                var pattern = item.Trim().Replace('/', '\\');
                if (String.Equals(pattern, relative, StringComparison.OrdinalIgnoreCase)) return true;
                if (pattern.IndexOfAny(new[] { '*', '?' }) >= 0)
                {
                    var regex = "^" + Regex.Escape(pattern).Replace("\\*", ".*").Replace("\\?", ".") + "$";
                    if (Regex.IsMatch(relative, regex, RegexOptions.IgnoreCase)) return true;
                }
            }
            return false;
        }

        private static string RunGit(string directory, string args)
        {
            return Run("git", "-C " + Q(directory) + " " + args, directory);
        }

        private static string Run(string exe, string args, string workingDirectory)
        {
            var info = new ProcessStartInfo(exe, args) { WorkingDirectory = workingDirectory, UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true, StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8 };
            using (var process = new Process { StartInfo = info })
            {
                process.Start();
                var stdoutTask = process.StandardOutput.ReadToEndAsync();
                var stderrTask = process.StandardError.ReadToEndAsync();
                process.WaitForExit();
                var stdout = stdoutTask.Result;
                var stderr = stderrTask.Result;
                if (process.ExitCode != 0) throw new InvalidOperationException(String.IsNullOrWhiteSpace(stderr) ? stdout : stderr.Trim());
                return stdout;
            }
        }

        private static void CopyTree(string from, string to, IEnumerable<string> excludedNames)
        {
            var excluded = new HashSet<string>(excludedNames, StringComparer.OrdinalIgnoreCase);
            Directory.CreateDirectory(to);
            foreach (var dir in Directory.GetDirectories(from))
            {
                if ((File.GetAttributes(dir) & FileAttributes.ReparsePoint) != 0) continue;
                var name = Path.GetFileName(dir);
                if (excluded.Contains(name)) continue;
                CopyTree(dir, Path.Combine(to, name), excludedNames);
            }
            foreach (var file in Directory.GetFiles(from))
            {
                if ((File.GetAttributes(file) & FileAttributes.ReparsePoint) != 0) continue;
                File.Copy(file, Path.Combine(to, Path.GetFileName(file)), true);
            }
        }

        private static string RelativePath(string root, string path)
        {
            var rootUri = new Uri(AppendSeparator(Path.GetFullPath(root)));
            var pathUri = new Uri(AppendSeparator(Path.GetFullPath(path)));
            return Uri.UnescapeDataString(rootUri.MakeRelativeUri(pathUri).ToString()).TrimEnd('/');
        }
        private static string AppendSeparator(string path) { return path.EndsWith(Path.DirectorySeparatorChar.ToString()) ? path : path + Path.DirectorySeparatorChar; }
        private static string Q(string value) { return "\"" + value.Replace("\"", "\\\"") + "\""; }
        private static bool IsInside(string candidate, string root)
        {
            var a = AppendSeparator(Path.GetFullPath(candidate)).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            var b = AppendSeparator(Path.GetFullPath(root));
            return a.StartsWith(b, StringComparison.OrdinalIgnoreCase);
        }
    }
}
