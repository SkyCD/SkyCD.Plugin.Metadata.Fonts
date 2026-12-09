using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Media;
using Xunit;
using SkyCD.Plugin.Metadata.Fonts.Models;
using SkyCD.TestSupport;

namespace SkyCD.Plugin.Metadata.Fonts.Tests;

public sealed class FontMetadataPluginTests
{
    [Fact]
    public async Task ExtractAsync_PublishesFamilyStyleVersionAndCopyright()
    {
        var font = FontFixtures.Sfnt("Source Serif Pro", "SemiBold", version: "Version 1.005",
            copyright: "Copyright 2020 Adobe", postScriptName: "SourceSerifPro-SemiBold");

        var result = await FontFixtures.ExtractAsync(font);

        Assert.Equal("Source Serif Pro", result[FontSchema.Family]);
        Assert.Equal("SemiBold", result[FontSchema.Subfamily]);
        Assert.Equal("Source Serif Pro SemiBold", result[FontSchema.FullName]);
        Assert.Equal("SourceSerifPro-SemiBold", result[FontSchema.PostScriptName]);
        Assert.Equal("Version 1.005", result[FontSchema.Version]);
        Assert.Equal("Copyright 2020 Adobe", result[FontSchema.Copyright]);
        Assert.DoesNotContain(FontSchema.FaceCount, result.Keys);
    }

    [Fact]
    public async Task ExtractAsync_OmitsFieldsTheFontDoesNotCarry()
    {
        var font = FontFixtures.Sfnt("Hummingbird", subfamily: null, version: null, copyright: null);

        var result = await FontFixtures.ExtractAsync(font);

        Assert.Equal("Hummingbird", result[FontSchema.Family]);
        Assert.DoesNotContain(FontSchema.Subfamily, result.Keys);
        Assert.DoesNotContain(FontSchema.Version, result.Keys);
        Assert.DoesNotContain(FontSchema.Copyright, result.Keys);
    }

    [Fact]
    public async Task ExtractAsync_ReportsTheFaceCountOfACollection()
    {
        var collection = FontFixtures.Collection(
            FontFixtures.Sfnt("First Face", "Bold"),
            FontFixtures.Sfnt("Second Face", "Italic"),
            FontFixtures.Sfnt("Third Face", "Book"));

        var result = await FontFixtures.ExtractAsync(collection, extension: ".ttc");

        Assert.Equal("First Face", result[FontSchema.Family]);
        Assert.Equal(3, result[FontSchema.FaceCount]);
    }

    [Fact]
    public async Task ExtractAsync_ReturnsNoValuesForADamagedFont()
    {
        var damaged = new byte[] { 0x00, 0x01, 0x00, 0x00, 0x00, 0x09, 0xFF, 0xFF, 0x00, 0x00, 0x00, 0x00 };

        var result = await FontFixtures.ExtractAsync(damaged);

        Assert.Empty(result);
    }

    [Fact]
    public async Task ExtractAsync_ReturnsNoValuesForBytesThatAreNotAFont()
    {
        var result = await FontFixtures.ExtractAsync("definitely not a font"u8.ToArray());

        Assert.Empty(result);
    }

    [Fact]
    public async Task DisabledCollection_ClaimsNoExtensionsAndPublishesNothing()
    {
        var plugin = new FontMetadataPlugin();
        plugin.ApplySettings(FontFixtures.Settings(collectionEnabled: false));

        Assert.Empty(plugin.Descriptor.Extensions);
        var result = await FontFixtures.GatherAsync(plugin, FontFixtures.Sfnt("Ignored"));

        Assert.Empty(result);
    }

    [Fact]
    public void ConfiguredExtensions_AreClaimedByTheDescriptor()
    {
        var plugin = new FontMetadataPlugin();
        plugin.ApplySettings(FontFixtures.Settings(extensions: "ttf;woff2"));

        Assert.Equal([".ttf", ".woff2"], plugin.Descriptor.Extensions);
    }

    [Fact]
    public async Task ExtractAsync_AcceptsAnOpenTypeFlavor()
    {
        var font = FontFixtures.Sfnt("CFF Face", sfntVersion: 0x4F54544F);

        var result = await FontFixtures.ExtractAsync(font, extension: ".otf");

        Assert.Equal("CFF Face", result[FontSchema.Family]);
    }

}
