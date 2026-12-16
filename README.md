[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.Metadata.Fonts?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.Metadata.Fonts?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Fonts/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.Metadata.Fonts/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Fonts/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.Metadata.Fonts/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Fonts/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# Font Metadata and Previews

SkyCD reads the name details stored inside your font files and keeps them in your catalog, so you can tell one font from another in the list instead of opening every file: the family name, the style such as Bold or Italic, the full name, the version string and the copyright notice. A font collection file, which packs several fonts into a single file, also reports how many fonts it holds. The plugin can draw a picture of your own sample text using the font's real letters, which gives the catalog a preview of how each font actually looks. Font files are only ever read; nothing is edited, converted or re-saved.

![The plugin's options page, reached under Options, Metadata, Fonts and Previews](.github/images/SkyCD.Plugin.Metadata.Fonts-options.png)

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "Font Metadata and Previews" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.Metadata.Fonts.0.1.5.nupkg` from the [releases page](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Fonts/releases).
2. A `.nupkg` file is a ZIP archive: extract it and copy the contents of its `lib/` folder into a new folder under your SkyCD plugin folder (set under **Options → Plugins → Plugin folder**).
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

The plugin is also published to the SkyCD marketplace feed and to the SkyCD GitHub Packages NuGet feed, so a private deployment can install it from either.

## Usage

1. Install the plugin as above. It adds no window of its own; its settings sit inside SkyCD's Options window under **Metadata → Fonts and Previews**, and the rest of its work happens while SkyCD reads your catalog.
2. Leave **Options → Events → When new item found → Include metadata** checked (it is on by default). This is the switch that asks SkyCD to read details from each file it finds.
3. Add a folder of font files: **Add To List → From Folder** and pick a folder such as `D:\Fonts`, or drop the folder onto the SkyCD window. SkyCD reads every file whose extension the plugin handles and records what it carries.
4. Select a font entry and press **Alt+Enter** (or the **Properties** toolbar button). The **Properties** tab lists the recorded values, for example `Family: DejaVu Sans`, `Subfamily: Bold Oblique`, `FullName: DejaVu Sans Bold Oblique`, `PostScriptName: DejaVuSans-BoldOblique`, `Version: Version 2.37`, `Copyright: Copyright (c) 2003 by DejaVu fonts team`. `PostScriptName` is the single word a document or a printing program uses to name the font, which matters when you hand files to a designer or a print shop. A field the font file does not carry is left out, so a short list means "the file never said", not "the value is blank". A `.ttc` or `.otc` collection adds `FaceCount`, the number of fonts inside the file, together with the names of the first readable font.
5. The recorded values are stored with the entry in your catalog file, so a catalog you back up or hand to somebody else carries them too.
6. For a preview picture, turn on **Generate a preview image for each font** under **Options → Metadata → Fonts and Previews**, set the sample text and size, and rescan the fonts. Then switch the browser to **Tiles**, **Small Icons** or **Large Icons** to see the drawn sample. The preview stays off after a fresh install because it means one rendered image per font.
7. A file the plugin cannot read, for example a truncated download or a damaged header, contributes no values and no preview, and the scan moves on to the next file. One bad font never stops a scan.

## Supported formats

- [TrueType (`.ttf`)](https://developer.apple.com/fonts/TrueType-Reference-Manual/)
- [OpenType (`.otf`)](https://learn.microsoft.com/en-us/typography/opentype/spec/)
- [Font collections (`.ttc`, `.otc`)](https://learn.microsoft.com/en-us/typography/opentype/spec/otff#font-collections)

Add other endings through the **Supported extensions** setting described under Configuration.

## Configuration

Open **Options → Metadata → Fonts and Previews**. **Save** keeps your values and applies them from the next indexing pass; **Cancel** leaves the stored values alone. Because the settings take part in what the plugin caches, rescan your fonts to refresh the results you already have.

- **Collect font metadata while indexing**: on by default, and the switch that lets the plugin read font files at all. Turning it off stops the plugin from looking at any font file, so neither the names nor the previews are produced.
- **Generate a preview image for each font**: off by default. When on, the plugin draws the sample text below with the font's own letters and stores the picture with the entry.
- **Preview text**: the text drawn into the preview, up to 200 characters, defaulting to `The quick brown fox jumps over the lazy dog`. Line breaks are kept and at most six lines are drawn; an empty box falls back to the default.
- **Preview text size (points)**: how large the sample letters are drawn, from 8 to 200, default 60.
- **Maximum previews per folder (0 = no limit)**: caps how many preview images are made for fonts sharing one folder, from 0 to 1000, default 0. Use it to keep a large font library from producing an image for every file in a single pass.
- **Supported extensions (semicolon separated)**: the file endings the plugin looks for, default `.ttf;.ttc;.otf;.otc`. Write entries with or without the leading dot; duplicates and invalid entries are dropped and the list is capped at 32 entries.

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Fonts/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: install the current .NET SDK (the version this repository pins is in `global.json`). The plugin builds from the published `SkyCD.SDK` package, so no SkyCD checkout is needed. Restore requires access to the SkyCD GitHub Packages feed configured in `NuGet.Config`.
- Build and test: `dotnet build src/SkyCD.Plugin.Metadata.Fonts/SkyCD.Plugin.Metadata.Fonts.csproj -c Release` and `dotnet test tests/SkyCD.Plugin.Metadata.Fonts.Tests/SkyCD.Plugin.Metadata.Fonts.Tests.csproj -c Release`. The configuration page has its own headless test project: `dotnet test tests/SkyCD.Plugin.Metadata.Fonts.Ui.Tests/SkyCD.Plugin.Metadata.Fonts.Ui.Tests.csproj -c Release`.

Licensed under [MIT](LICENSE). Bundled dependencies retain their own licenses. The preview image is drawn with [SkiaSharp](https://github.com/dotnet/SkiaSharp), an open source drawing library.