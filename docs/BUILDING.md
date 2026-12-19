# Building VisualME7Logger

This project supports both Unix-style (bash/Makefile) and Windows batch file builds.

## Unix-style Build (Recommended)

If you're using bash (Cygwin, MSYS, Git Bash, WSL, or any Unix system), use the Makefile:

```bash
# Build Debug (default)
make

# Build Release
make release

# Framework-dependent publish folder
make publish

# Build the MSI installer
make installer

# Clean build artifacts
make clean
```

## Windows

```bat
REM Build Debug (default)
build.bat

REM Build Release
build.bat release

REM Framework-dependent publish folder
build.bat publish

REM Build the MSI installer
build.bat installer
```

## Prerequisites

- **.NET 10 SDK** to build. End users need the **.NET 10 Desktop Runtime (x64)**.
- Output dirs are `VisualME7Logger/bin/Debug` and `VisualME7Logger/bin/Release`. The solution also builds `VisualME7Logger.Output` and `LDRPIDTool`.
- The MSI is framework-dependent and installs both apps to `%ProgramFiles%\VisualME7Logger`. It does not bundle me7-logger.
- Dependabot opens weekly grouped NuGet and GitHub Actions update pull requests.
- GitHub Actions runs `build.bat` on Windows for pushes and pull requests. Pull requests and default-branch pushes also build the MSI.
- Version comes from `git describe --tags --abbrev=4 --always --dirty`. File and assembly versions use the numeric tag; the window title shows the full describe string.

## Releases

Stable tags are date tags `vYYYY.MM.DD.N`, for example `v2026.12.18.0`. An optional suffix such as `-rc1` publishes a GitHub pre-release. Pushing the tag runs the Release workflow: it builds the MSI, writes notes with [git-cliff](https://git-cliff.org) from [`cliff.toml`](../cliff.toml), and publishes the GitHub release.

Preview unreleased notes locally with git-cliff. Pass `--offline` so the preview does not call the GitHub API:

```shell
git cliff --offline --unreleased
```

Then tag and push:

```shell
git tag v2026.12.18.0
git push origin v2026.12.18.0
```

The release asset is `VisualME7Logger-<tag>.msi`. me7-logger is a separate download.

Install steps: [INSTALL.md](INSTALL.md).
