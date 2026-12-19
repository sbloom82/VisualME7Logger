# VisualME7Logger

Graphical tools for logging real time performance statistics from VW and Audi automobiles

## Building

This project supports both Unix-style (bash/Makefile) and Windows batch file builds.

### Unix-style Build (Recommended)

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

### Windows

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

### Prerequisites

- **.NET 10 SDK** to build. End users need the **.NET 10 Desktop Runtime (x64)**.
- Output dirs are `VisualME7Logger/bin/Debug` and `VisualME7Logger/bin/Release`. The solution also builds `VisualME7Logger.Output` and `LDRPIDTool`.
- The MSI is framework-dependent and installs both apps to `%ProgramFiles%\VisualME7Logger`. It does not bundle me7-logger.
- Dependabot opens weekly grouped NuGet and GitHub Actions update pull requests.
- GitHub Actions runs `build.bat` on Windows for pushes and pull requests. Pull requests and default-branch pushes also build the MSI.
- Version comes from `git describe --tags --abbrev=4 --always --dirty`. File and assembly versions use the numeric tag; the window title shows the full describe string.

## Releases

Stable tags are date tags `vYYYY.MM.DD.N`, for example `v2026.12.18.0`. An optional suffix such as `-rc1` publishes a GitHub pre-release. Pushing the tag runs the Release workflow: it builds the MSI, writes notes with [git-cliff](https://git-cliff.org) from [`cliff.toml`](cliff.toml), and publishes the GitHub release.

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

## Install

Run the MSI from `make installer` / `build.bat installer`. Setup checks for the .NET 10 Desktop Runtime and adds Start Menu and Desktop shortcuts for VisualME7Logger and LDRPIDTool.

## File locations

The installed program is read-only under Program Files. Writable files live in the user profile:

- Settings: `%AppData%\VisualME7Logger\VisualME7Logger.cfg.xml`
- Logs, ECU files, images, defs, and the suggested logger tools folder: `%USERPROFILE%\Documents\VisualME7Logger\` (`logs\`, `ecus\`, `images\`, `defs\`, `me7-logger\`)
- Session dump: `%LocalAppData%\VisualME7Logger\VisualME7LoggerOutput.txt`

On first run, an old `VisualME7Logger.cfg.xml` next to the executable is copied into AppData. Empty Documents folders are seeded from the samples shipped with the app:

- ECU files written by `me7info ecu`: `example.ecu` (`4B0906018DA-0006`), `4Z7907551R-0003.ecu`, and `8D0907551M-0002.ecu` (S4)
- Flash images: `example.bin`, `4Z7907551R-0003.bin`, and `8D0907551M-0002.bin`
- Configs: the original names `example_log.cfg`, `log_typical.cfg`, `log_4cyl_basic.cfg`, `log_vcds.cfg`, `Allroad-Config.cfg`, and the two templates, rewritten in current me7-logger syntax
- Legacy `defs\me7_std.map` and `defs\me7_alias.map`, with `defs\README.md` noting that current me7-logger tools do not use them

The 4-cylinder configs point at `example.ecu`. `log_vcds.cfg` and `Allroad-Config.cfg` point at `4Z7907551R-0003.ecu`. The S4 sample is `8D0907551M-0002.bin` and `8D0907551M-0002.ecu`.

## Logger folder

me7-logger is not installed by the MSI. Download the Windows zip from [nyetlabs/me7-logger releases](https://github.com/nyetlabs/me7-logger/releases). The asset name is `me7-logger-<version>-windows-amd64.zip`, for example `me7-logger-0.1.6-windows-amd64.zip`.

Unpack it so `me7logger.exe`, `me7info.exe`, and `config\` sit in `%USERPROFILE%\Documents\VisualME7Logger\me7-logger`. The zip's top folder is `me7-logger-<version>-windows-amd64`; rename that folder to `me7-logger`, or point **File > Set Logger Folder...** at the unpacked folder. You can also pass the folder as the first command-line argument.

If LoggerHome is unset, VisualME7Logger looks in that Documents folder first, then `..\me7-logger\build` from a local checkout.

**Tools > Create ECU File** runs `me7info ecu <bin>` and writes `<bin>.ecu` into `Documents\VisualME7Logger\ecus`. The old command name `me7info generate` is now `me7info ecu`.

Classic ME7L layout is still accepted when `LoggerHome\bin\ME7Logger.exe` and `defs\` or `ME7Info.exe` are present:

- `LoggerHome\bin\ME7Logger.exe`
- `LoggerHome\bin\ME7Info.exe`

COM and default USB logging work with me7-logger. Stop sends `SIGINT` and waits so the logger can end the session. `Process.Kill` runs only if that fails. The log window shows live logger stderr in Session Output. A lone `\r` status refresh rewrites that line in place, matching the CLI. Modern me7-logger stdout and stderr are read as UTF-8 so units such as `°C` stay intact. Known GUI gaps: FTDI flags `-f`/`-S`/`-D`/`-L` are rejected, and `Log started at:` uses the Windows locale date format.

Integrates software commonly used to log engine performance of Audi and VW automobiles and make a graphical user interface to aid in ease of use and user experience:

- me7logger
- me7info
- ME7Check

Display real time logged data onto chart and labels.
Features:

- UI allows for easy configuration of logged variables and communication settings
- Playback from a log file
- Customize variables shown on the chart including min/max range, line color and thickness
- Display calculated values on the chart
- Zoom in and out
- Fast Forward data from log file
- Integration between chart and grid control

![Measurements](docs/measurements.png)
![Options](docs/options.png)
![Expressions](docs/expressions.png)
![Graphdata](docs/graphdata.png)
![Profiles](docs/profiles.png)
![Example Graph](docs/graph1.png)
![Example Graph](docs/graph2.png)

Extras:

Checksum validation:

![Checkums](docs/checksum.png)

EEProm Tools:

Read/Write/Clone VIN, IMMO AND SKC as well as Checksum correction and Death Code Fix.

![EEPROM](docs/eeprom.png)
