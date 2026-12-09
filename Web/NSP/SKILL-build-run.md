# SKILL: Build & Run — NSP Project

## When to Use This Skill

Use this skill when:
- Asked to **build** the project
- Asked to **run** or **start** the application
- Performing **automated verification** after implementing a screen spec
- Diagnosing build errors or runtime startup failures

---

## 1. Prerequisites (Verify Once)

Before running any build or run command, confirm these paths exist on this machine.
If any path is different, stop and ask the user for the correct path.

| Item | Expected Path |
|---|---|
| MSBuild | `C:\Programs\BuildTools\MSBuild\Current\Bin\MSBuild.exe` |
| IIS Express | `C:\Program Files\IIS Express\iisexpress.exe` |
| Project root | `C:\01_Work\TMMIN\GTopas\SourceCode\New-SPS\Web\NSP` |
| Solution file | `NSP.csproj` (inside project root) |
| App base URL | `http://localhost:8080` |

---

## 2. Build

### Step 1 — Restore NuGet packages

```powershell
& nuget restore "$projectRoot\NSP.sln"
```

> Skip if no new packages were added since last build.

### Step 2 — Build

```powershell
$msbuild  = "C:\Programs\BuildTools\MSBuild\Current\Bin\MSBuild.exe"
$project  = "C:\01_Work\TMMIN\GTopas\SourceCode\New-SPS\Web\NSP\NSP.csproj"

& $msbuild $project /t:Build /p:Configuration=Debug /verbosity:minimal
```

### Interpret Build Output

| Output contains | Meaning | Action |
|---|---|---|
| `Build succeeded` | OK | Proceed to Run |
| `Error(s)` | Compile error | Read ALL errors, find root cause, fix, rebuild |
| `Warning(s)` only | OK | Proceed — warnings do not block run |
| `Could not load file or assembly` | Missing DLL | Run NuGet restore first |

> ❌ Never fix only the first error and immediately rebuild — read ALL errors first.

---

## 3. Run (IIS Express)

### Start IIS Express as background job

```powershell
$iisExpress  = "C:\Program Files\IIS Express\iisexpress.exe"
$projectPath = "C:\01_Work\TMMIN\GTopas\SourceCode\New-SPS\Web\NSP"
$port        = 8080

$job = Start-Job -ScriptBlock {
    param($exe, $path, $p)
    & $exe /path:$path /port:$p
} -ArgumentList $iisExpress, $projectPath, $port

Write-Host "IIS Express starting on http://localhost:$port ..."
```

### Wait for IIS Express to be ready

```powershell
$maxWait = 30  # seconds
$elapsed = 0
do {
    Start-Sleep -Seconds 1
    $elapsed++
    try {
        $r = Invoke-WebRequest -Uri "http://localhost:8080" -UseBasicParsing -TimeoutSec 2 -ErrorAction Stop
        Write-Host "IIS Express is ready."
        break
    } catch { }
} while ($elapsed -lt $maxWait)

if ($elapsed -ge $maxWait) {
    Write-Host "ERROR: IIS Express did not start within $maxWait seconds."
    Stop-Job $job; Remove-Job $job; exit 1
}
```

### Stop IIS Express (after done)

```powershell
Stop-Job $job
Remove-Job $job
Get-Process iisexpress -ErrorAction SilentlyContinue | Stop-Process -Force
```

---

## 4. Automated Verification After Spec Implementation

Run this after every screen implementation. The agent must not mark a task done until this passes.

### Step 1 — Build

Run section §2. If build fails → fix errors → rebuild. Do not proceed to Step 2 until build succeeds.

### Step 2 — Start IIS Express

Run section §3 (Start + Wait).

### Step 3 — Login

```powershell
$baseUrl  = "http://localhost:8080"
$username = "nsp.admin"
$password = "a"

# Create session to persist cookies
$session = New-Object Microsoft.PowerShell.Commands.WebRequestSession

# GET login page — extract antiforgery token
$loginPage = Invoke-WebRequest -Uri "$baseUrl/Login" `
    -Session $session -UseBasicParsing

$token = ($loginPage.InputFields | Where-Object { $_.name -eq "__RequestVerificationToken" }).value
if (-not $token) {
    Write-Host "ERROR: Could not get antiforgery token from login page."
    exit 1
}

# POST login
$loginResult = Invoke-WebRequest -Uri "$baseUrl/Login" `
    -Method POST `
    -Session $session `
    -UseBasicParsing `
    -Body @{
        UserName                  = $username
        Password                  = $password
        __RequestVerificationToken = $token
    }

# Verify login succeeded — should redirect away from /Account/Login
if ($loginResult.BaseResponse.ResponseUri -like "*Login*") {
    Write-Host "ERROR: Login failed. Check credentials or login URL."
    exit 1
}
Write-Host "Login OK."
```

### Step 4 — Open the Implemented Screen

```powershell
# screenUrl comes from the screen's RoutePrefix
# e.g., "InventoryTaking/IntakPeriodMaintenance"
$screenUrl = "$baseUrl/{Module}/{ScreenName}"

$screenPage = Invoke-WebRequest -Uri $screenUrl -Session $session -UseBasicParsing

# Verify HTTP 200
if ($screenPage.StatusCode -ne 200) {
    Write-Host "ERROR: Screen returned HTTP $($screenPage.StatusCode)"
    exit 1
}

# Check for error indicators in HTML
$errorPatterns = @(
    "An error occurred",
    "Object reference not set",
    "NullReferenceException",
    "HTTP 500",
    "Server Error",
    "Stack Trace",
    "Exception Details"
)
foreach ($pattern in $errorPatterns) {
    if ($screenPage.Content -match $pattern) {
        Write-Host "ERROR: Page contains error: '$pattern'"
        Write-Host "→ Open browser, check browser console and NLog output."
        exit 1
    }
}
Write-Host "Screen load OK (HTTP 200, no error markers)."
```

### Step 5 — Test Search Operation

```powershell
# Get fresh antiforgery token from the screen page
$screenToken = ($screenPage.InputFields | Where-Object { $_.name -eq "__RequestVerificationToken" }).value

$searchResult = Invoke-WebRequest -Uri "$baseUrl/{Module}/{ScreenName}/Search" `
    -Method POST `
    -Session $session `
    -UseBasicParsing `
    -Headers @{ "X-Requested-With" = "XMLHttpRequest" } `
    -Body @{
        __RequestVerificationToken = $screenToken
        # Add filter fields as needed — leave blank to search all
    }

if ($searchResult.StatusCode -ne 200) {
    Write-Host "ERROR: Search returned HTTP $($searchResult.StatusCode)"
    exit 1
}

# A valid response is either a grid partial (HTML) or JSON — not an error page
if ($searchResult.Content -match "Exception|Stack Trace|Server Error") {
    Write-Host "ERROR: Search returned an error response."
    exit 1
}
Write-Host "Search OK."
```

### Step 6 — Evaluate and Fix

| Result | Action |
|---|---|
| All steps pass | ✅ Mark task done. Stop IIS Express. |
| Build fails | Fix compile errors → rebuild → rerun from Step 1 |
| Login fails | Check login URL (`/Account/Login`), check credentials, check session cookie |
| Screen returns HTTP 500 | Open NLog output → read full error → fix root cause → rebuild → rerun from Step 1 |
| Screen shows error text | Open browser manually at the URL → inspect error → fix → rebuild → rerun |
| Search fails | Check controller action, SQL file, repository → fix → rebuild → rerun from Step 1 |

### Step 7 — Stop IIS Express

Always stop IIS Express after verification — do not leave it running.

```powershell
Get-Process iisexpress -ErrorAction SilentlyContinue | Stop-Process -Force
```

---

## 5. Common Errors

| Error | Root Cause | Fix |
|---|---|---|
| `iisexpress.exe: port in use` | Previous instance not stopped | `Get-Process iisexpress \| Stop-Process -Force` |
| `HTTP 403 on screen URL` | Referer validation failed | Check `Startup()` referer whitelist |
| `HTTP 302 redirect to login` | Session/cookie expired | Redo login step |
| `Object reference not set` on screen load | `ViewData["Header"]` is null | Check `Index()` GET action sets ViewData |
| `No antiforgery token found` | Login page URL is wrong | Confirm login URL with user |
| `Build: assembly not found` | Missing NuGet package | Run NuGet restore, then rebuild |
| `Could not find SQL file` | SQL file path mismatch | Check `/SQL/{Module}/{Screen}/` folder exists and matches `db.Fetch` call |

---

## 6. Manual Fallback

If PowerShell verification is not possible (tool restrictions, proxy issues), fall back to manual steps:

```
1. Build via §2
2. Open Visual Studio → F5 (starts IIS Express automatically)
3. Browser opens at http://localhost:8080
4. Login: nsp.admin / a
5. Navigate: menu → {Module} → {ScreenName}
6. Test: Search with empty filter → verify grid loads or shows "No data found"
7. Report any errors found
```

---

## 7. NLog — Reading Runtime Errors

NLog output location (default):

```
{project root}/Logs/nsp-{date}.log
```

To tail the log during verification:

```powershell
Get-Content "C:\01_Work\TMMIN\GTopas\SourceCode\New-SPS\Web\NSP\Logs\nsp-$(Get-Date -Format 'yyyy-MM-dd').log" -Wait -Tail 50
```
