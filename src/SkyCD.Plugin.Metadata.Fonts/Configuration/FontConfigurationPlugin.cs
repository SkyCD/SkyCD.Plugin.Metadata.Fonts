using System.Collections.Generic;
using SkyCD.Plugin.Metadata.Fonts.Models;
using SkyCD.SDK.UI.Configuration;
using SkyCD.SDK.Database.PluginData;
using SkyCD.SDK.UI;

namespace SkyCD.Plugin.Metadata.Fonts.Configuration;

public sealed class FontConfigurationPlugin : IPluginConfigurationCapability
{
    public FontConfigurationPlugin(IPluginDatabaseService database, IUserInterfaceService? userInterface = null)
    {
        ConfigurationPages = new Dictionary<string, IPluginConfigurationPage>
        {
            ["fonts.settings"] = new FontOptionsPage(database.GetSettingsCollection<FontSettingsRecord, string>(), userInterface)
        };
    }

    public IReadOnlyDictionary<string, IPluginConfigurationPage> ConfigurationPages { get; }
}
