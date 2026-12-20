using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Collections;
using SkyCD.SDK.Services;
using SkyCD.SDK.Capabilities.Media;
using SkyCD.Plugin.Metadata.Fonts.Exceptions;
using SkyCD.Plugin.Metadata.Fonts.Models;

namespace SkyCD.Plugin.Metadata.Fonts;

/// <summary>
/// Publishes the family, style, version and copyright of a font, or of the first face of a ttc/otc
/// collection together with the face count.
/// </summary>
/// <remarks>
/// Only values the name table actually carries are published, so "unknown" stays distinguishable from an
/// empty string. Disabling collection, an unreadable face, a missing name table and an oversized table all
/// yield the same "no values" result instead of a failure, so a scan never stops on one damaged font.
/// </remarks>
public sealed class FontMetadataPlugin : IMetadataGatherer, IDisposable
{
    public string SourceId => FontSchema.MetadataSchemaId;
    public string DisplayName => "Font Metadata";
    public bool IsSupported(MetadataGatheringInput input) =>
        input.MatchesFile(SupportedExtensions, ContentTypes);

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Skip(SourceId));

    private const int ProviderPriority = 20;

    private readonly FontPluginOptions options;
    private volatile FontSettings settings = FontSettings.Default;
    private readonly IPluginSettingsCollection<FontSettingsRecord, string>? storedSettings;

    public FontMetadataPlugin(IPluginDatabaseService? database = null)
        : this(FontPluginOptions.Default)
    {
        if (database is not null)
        {
            storedSettings = database.GetSettingsCollection<FontSettingsRecord, string>();
            OnSettingsChanged(this, storedSettings.Get());
            storedSettings.Changed += OnSettingsChanged;
        }
    }

    public FontMetadataPlugin(FontPluginOptions options)
    {
        this.options = options ?? throw new ArgumentNullException(nameof(options));
    }

    public IReadOnlyList<string> SupportedExtensions => settings.CollectionEnabled ? settings.Extensions : [];
    private IReadOnlyList<string> ContentTypes => settings.CollectionEnabled ? FontSchema.ContentTypes : [];
    public int GatheringPriority => ProviderPriority;
    public bool IsOptIn => false;

    public void ApplySettings(IReadOnlyDictionary<string, string?> settings) =>
        this.settings = FontSettings.From(settings);

    private void OnSettingsChanged(object? sender, FontSettingsRecord value) => ApplySettings(value.ToDictionary());

    public void Dispose()
    {
        if (storedSettings is not null) storedSettings.Changed -= OnSettingsChanged;
    }

    public Task<MetadataGatheringResult> GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, MetadataGatheringInput input, CancellationToken cancellationToken)
    {
        if (!IsSupported(input))
            return Task.FromResult(MetadataGatheringResult.Skip(SourceId));

        var current = settings;
        if (!current.CollectionEnabled)
        {
            input.Progress?.Report(new MediaProgress(1));
            return Task.FromResult(MetadataGatheringResult.Skip(SourceId));
        }

        IReadOnlyList<FontFace> faces;
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            var stream = input.Stream;
            if (!stream.CanSeek)
                return Task.FromResult(MetadataGatheringResult.Skip(SourceId));
            faces = FontFile.ReadFaces(stream, options, cancellationToken);
        }
        catch (FontFormatException)
        {
            input.Progress?.Report(new MediaProgress(1));
            return Task.FromResult(MetadataGatheringResult.Skip(SourceId));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            input.Progress?.Report(new MediaProgress(1));
            return Task.FromResult(MetadataGatheringResult.Skip(SourceId));
        }

        input.Progress?.Report(new MediaProgress(0.8));
        WriteProperties(properties, faces[0], faces.Count);
        input.Progress?.Report(new MediaProgress(1));
        return Task.FromResult(MetadataGatheringResult.Success(SourceId));
    }

    private static void WriteProperties(IDictionary<string, object> properties, FontFace face, int faceCount)
    {
        ArgumentNullException.ThrowIfNull(face);

        AddText(properties, FontSchema.Family, face.Family);
        AddText(properties, FontSchema.Subfamily, face.Subfamily);
        AddText(properties, FontSchema.FullName, face.FullName);
        AddText(properties, FontSchema.PostScriptName, face.PostScriptName);
        AddText(properties, FontSchema.Version, face.Version);
        AddText(properties, FontSchema.Copyright, face.Copyright);
        if (faceCount > 1)
        {
            properties[FontSchema.FaceCount] = faceCount;
        }

    }

    private static void AddText(IDictionary<string, object> properties, string key, string? text)
    {
        if (!string.IsNullOrWhiteSpace(text))
        {
            properties[key] = text;
        }
    }
}
