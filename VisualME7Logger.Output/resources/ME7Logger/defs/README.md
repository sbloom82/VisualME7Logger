# Legacy ME7Info map files

`me7_std.map` and `me7_alias.map` are leftover files from classic ME7Info.

Current me7-logger tools do not read them. `me7info ecu` and `me7logger` use `config\` beside the logger executable. VisualME7Logger does not open this folder.

These maps are only useful with a classic ME7L install, where ME7Info looks for `defs\` under the logger home.
