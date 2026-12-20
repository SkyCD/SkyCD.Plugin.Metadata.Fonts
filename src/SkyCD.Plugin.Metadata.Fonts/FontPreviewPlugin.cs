using SkyCD.SDK.Properties;
using System;
using System.IO;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Collections;
using SkyCD.SDK.Services;
using SkyCD.SDK.Capabilities.Media;
using SkyCD.Plugin.Metadata.Fonts.Exceptions;
using SkyCD.Plugin.Metadata.Fonts.Export;
using SkyCD.Plugin.Metadata.Fonts.Models;

namespace SkyCD.Plugin.Metadata.Fonts;

/// <summary>
/// Generates the optional font preview as an index-time image, so the catalog can present a sample of the
/// font's own glyphs next to its metadata.
/// </summary>
/// <remarks>
/// A disabled option, a font above the size bound, an unreadable glyph set and a reached per-folder limit all
/// yield an empty artifact list, the explicit "no preview" state. Metadata extraction is never affected by a
/// preview failure.
/// </remarks>
public sealed class FontPreviewPlugin : IMetadataGatherer, IDisposable
{
    public string SourceId => FontSchema.PreviewSchemaId;
    public string DisplayName => "Font Preview";
    public bool IsSupported(MetadataGatheringInput input) =>
        input.MatchesFile(SupportedExtensions, ContentTypes);

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Skip(SourceId));

    private const int ProviderPriority = 20;
    private const int ReadBufferBytes = 64 * 1024;

    private readonly FontPluginOptions options;
    private readonly PreviewLimitTracker limits = new();
    private readonly Func<byte[], SkiaSharp.SKTypeface?>? createTypeface;
    private volatile FontSettings settings = FontSettings.Default;
    private readonly IPluginSettingsCollection<FontSettingsRecord, string>? storedSettings;

    public FontPreviewPlugin(IPluginDatabaseService? database = null)
        : this(FontPluginOptions.Default)
    {
        if (database is not null)
        {
            storedSettings = database.GetSettingsCollection<FontSettingsRecord, string>();
            OnSettingsChanged(this, storedSettings.Get());
            storedSettings.Changed += OnSettingsChanged;
        }
    }

    public FontPreviewPlugin(FontPluginOptions options)
        : this(options, null)
    {
    }

    internal FontPreviewPlugin(FontPluginOptions options, Func<byte[], SkiaSharp.SKTypeface?>? createTypeface)
    {
        this.options = options ?? throw new ArgumentNullException(nameof(options));
        this.createTypeface = createTypeface;
    }

    public IReadOnlyList<string> SupportedExtensions => settings.CollectionEnabled && settings.PreviewsEnabled ? settings.Extensions : [];
    private IReadOnlyList<string> ContentTypes => settings.CollectionEnabled && settings.PreviewsEnabled ? FontSchema.ContentTypes : [];
    public int GatheringPriority => ProviderPriority;
    public bool IsOptIn => false;

    public void ApplySettings(IReadOnlyDictionary<string, string?> settings) =>
        this.settings = FontSettings.From(settings);

    private void OnSettingsChanged(object? sender, FontSettingsRecord value) => ApplySettings(value.ToDictionary());

    public void Dispose()
    {
        if (storedSettings is not null) storedSettings.Changed -= OnSettingsChanged;
    }

    public async Task<MetadataGatheringResult> GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, MetadataGatheringInput input, CancellationToken cancellationToken)
    {
        if (!IsSupported(input))
            return MetadataGatheringResult.Skip(SourceId);

        var current = settings;
        if (!current.CollectionEnabled || !current.PreviewsEnabled)
        {
            input.Progress?.Report(new MediaProgress(1));
            return MetadataGatheringResult.Skip(SourceId);
        }

        var signature = string.Join('|', current.PreviewSize, current.PreviewLimitPerFolder, current.PreviewText,
            current.PreviewsEnabled);
        if (!limits.TryReserve(input.GroupKey, current.PreviewLimitPerFolder, signature))
        {
            input.Progress?.Report(new MediaProgress(1));
            return MetadataGatheringResult.Skip(SourceId);
        }

        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            var source = input.Stream;
            var length = source.CanSeek ? source.Length :
                properties.TryGetValue("Length", out var value) && value is long knownLength ? knownLength : 0;
            if (length <= 0 || length > Math.Min(options.MaxFontBytes, int.MaxValue))
            {
                limits.Release(input.GroupKey);
                input.Progress?.Report(new MediaProgress(1));
                return MetadataGatheringResult.Skip(SourceId);
            }

            input.Progress?.Report(new MediaProgress(0.3));
            var data = await ReadAllAsync(source, (int)length, cancellationToken).ConfigureAwait(false);
            input.Progress?.Report(new MediaProgress(0.6));

            var image = FontPreviewRenderer.Render(data, current.PreviewText, current.PreviewSize, options,
                cancellationToken, createTypeface);
            input.Progress?.Report(new MediaProgress(1));
            properties[KnownPropertyKeys.Thumbnail] = image;
            return MetadataGatheringResult.Success(SourceId);
        }
        catch (OperationCanceledException)
        {
            limits.Release(input.GroupKey);
            throw;
        }
        catch (FontPreviewException)
        {
            limits.Release(input.GroupKey);
            input.Progress?.Report(new MediaProgress(1));
            return MetadataGatheringResult.Skip(SourceId);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            limits.Release(input.GroupKey);
            input.Progress?.Report(new MediaProgress(1));
            return MetadataGatheringResult.Skip(SourceId);
        }
    }

    private static async Task<byte[]> ReadAllAsync(Stream source, int length, CancellationToken cancellationToken)
    {
        var buffer = new byte[length];
        var offset = 0;
        while (offset < length)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var chunk = Math.Min(ReadBufferBytes, length - offset);
            var read = await source.ReadAsync(buffer.AsMemory(offset, chunk), cancellationToken).ConfigureAwait(false);
            if (read == 0)
                throw new FontTruncatedSourceException();

            offset += read;
        }

        return buffer;
    }
}
