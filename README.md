# VisualME7Logger

Graphical tools for logging real time performance statistics from VW and Audi automobiles

## Documentation

- [Building](docs/BUILDING.md)
- [Install](docs/INSTALL.md)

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

COM and default USB logging work with me7-logger. Stop sends `SIGINT` and waits so the logger can end the session. `Process.Kill` runs only if that fails. The log window shows live logger stderr in Session Output. A lone `\r` status refresh rewrites that line in place, matching the CLI. Modern me7-logger stdout and stderr are read as UTF-8 so units such as `°C` stay intact. `.ecu`, `.cfg`, and CSV are read as UTF-8 when the bytes are valid, otherwise Latin-1. `.cfg` is written as UTF-8. Known GUI gaps: FTDI flags `-f`/`-S`/`-D`/`-L` are rejected, and `Log started at:` uses the Windows locale date format.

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
