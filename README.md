# Font Metadata and Previews for SkyCD

See font names, version details, and a sample of the actual glyphs in your catalog.

## Install and use

Open **Options → Plugins → Browse** in SkyCD 3. Search for **Font Metadata and Previews**, install it, and restart SkyCD. Scan or rescan the media you want the plugin to inspect.

## Supported formats

- [TrueType (`.ttf`)](https://developer.apple.com/fonts/TrueType-Reference-Manual/)
- [OpenType (`.otf`)](https://learn.microsoft.com/en-us/typography/opentype/spec/)
- [Font collections (`.ttc`, `.otc`)](https://learn.microsoft.com/en-us/typography/opentype/spec/otff#font-collections)

## Run the tests

With the .NET 10 SDK and read access to the SkyCD GitHub Packages NuGet source, run:

    dotnet test tests/SkyCD.Plugin.Metadata.Fonts.Tests/SkyCD.Plugin.Metadata.Fonts.Tests.csproj -c Release

## License

[MIT](LICENSE). The [original SkyCD notice](NOTICE-SkyCD-BSD-2-Clause.txt) applies to code extracted from SkyCD. Bundled dependencies retain their own licenses.
