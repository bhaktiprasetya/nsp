# NSP Publish Studio

Windows desktop tool for building a partial publish package from the NSP web project.

## Requirements

- Windows 10 or later
- Visual Studio 2019/2022 or Build Tools with the .NET desktop and ASP.NET/web build components
- .NET Framework 4.8 Developer Pack
- Git for Windows on `PATH`
- NuGet packages restored in `Web/packages`; if any are missing, configure `NUGET_PATH` to a `nuget.exe` executable

## Run

Open `ManualPublishTool.sln` and press **F5**, or build `ManualPublishTool.csproj` in Release configuration. On first launch, the tool searches parent folders for `NSP.sln`. Use **Browse** if the solution is elsewhere.

## Package behavior

- **Local changes** reads tracked modifications and untracked files from Git status against `HEAD`.
- **Date range** scans the first-parent history of the current `HEAD`, using the committer date and inclusive local calendar dates. If one path changes more than once, the file list keeps the version from its latest first-parent commit in the range and shows that commit next to the path.
- Source files under `NSP` that end in `.cs` or `.resx` map to `bin/NSP.dll`; other files map only when their path is declared as a `Content` item in the snapshot's `NSP.csproj`. Files outside the web project, undeclared files such as backups, and deleted files are shown but excluded.
- A Release rebuild and Web Application Package run in a temporary source snapshot. Date-range builds use the newest commit in the range as the build snapshot. The original working copy is not used as the MSBuild output directory.
- The selected publish artifacts and `publish-manifest.txt` are written to a new `NSP-patch-*` directory under the chosen output folder. Existing package folders are not overwritten.
- The temporary build copy removes duplicate MSBuild imports and skips explicit `Content` entries whose source files are missing; these adjustments are recorded in the manifest.
- The tool creates a file package only. It does not copy files to a server, restart IIS, or apply deletion actions.

Review the manifest before using a package. The mapping from source files to publish artifacts is based on the NSP web project layout; changes to build targets or project item rules may require updating that mapping.
