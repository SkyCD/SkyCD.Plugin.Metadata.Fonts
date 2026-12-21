using System.Collections.Generic;
using System.Globalization;
using SkyCD.SDK.Database.Collections;

namespace SkyCD.Plugin.Metadata.Fonts.Models;

public sealed record FontSettingsRecord : IModel<string>
{
    public string Id => "settings";
    public bool CollectionEnabled { get; init; } = FontSettings.Default.CollectionEnabled;
    public bool PreviewsEnabled { get; init; } = FontSettings.Default.PreviewsEnabled;
    public string PreviewText { get; init; } = FontSettings.Default.ToDictionary()[FontSettings.PreviewTextKey]!;
    public int PreviewSize { get; init; } = FontSettings.Default.PreviewSize;
    public int PreviewLimitPerFolder { get; init; } = FontSettings.Default.PreviewLimitPerFolder;
    public string Extensions { get; init; } = FontSettings.Default.ToDictionary()[FontSettings.ExtensionsKey]!;

    public IReadOnlyDictionary<string, string?> ToDictionary() => new Dictionary<string, string?>
    {
        [FontSettings.CollectionEnabledKey] = CollectionEnabled.ToString(),
        [FontSettings.PreviewsEnabledKey] = PreviewsEnabled.ToString(),
        [FontSettings.PreviewTextKey] = PreviewText,
        [FontSettings.PreviewSizeKey] = PreviewSize.ToString(CultureInfo.InvariantCulture),
        [FontSettings.PreviewLimitPerFolderKey] = PreviewLimitPerFolder.ToString(CultureInfo.InvariantCulture),
        [FontSettings.ExtensionsKey] = Extensions,
    };

    public static FontSettingsRecord From(IReadOnlyDictionary<string, string?> values)
    {
        var normalized = FontSettings.From(values);
        values = normalized.ToDictionary();
        return new FontSettingsRecord
        {
            CollectionEnabled = normalized.CollectionEnabled,
            PreviewsEnabled = normalized.PreviewsEnabled,
            PreviewText = values[FontSettings.PreviewTextKey]!,
            PreviewSize = normalized.PreviewSize,
            PreviewLimitPerFolder = normalized.PreviewLimitPerFolder,
            Extensions = values[FontSettings.ExtensionsKey]!,
        };
    }
}
