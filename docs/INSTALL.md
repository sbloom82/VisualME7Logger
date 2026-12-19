# Installing VisualME7Logger

Download `VisualME7Logger-<tag>.msi` from the GitHub release, or build it with `make installer` / `build.bat installer`. Setup checks for the [.NET 10 Desktop Runtime (x64)](https://aka.ms/dotnet/10.0/windowsdesktop-runtime-win-x64.exe) and adds Start Menu and Desktop shortcuts for VisualME7Logger and LDRPIDTool. The SDK, console runtime, ASP.NET runtime, and .NET 8 Desktop runtime are not sufficient.

The MSI is framework-dependent and installs both apps to `%ProgramFiles%\VisualME7Logger`. It does not bundle me7-logger.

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

To build from source, see [BUILDING.md](BUILDING.md).
