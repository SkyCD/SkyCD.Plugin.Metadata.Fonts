using System.Threading;
using System.Threading.Tasks;
using SkyCD.Plugin.Metadata.Fonts.Models;
using SkyCD.SDK.Capabilities.Configuration;
using SkyCD.SDK.Collections;
using SkyCD.SDK.Services;

namespace SkyCD.Plugin.Metadata.Fonts.Configuration;

internal sealed class FontOptionsPage(IPluginSettingsCollection<FontSettingsRecord, string> storage,
    IUserInterfaceService? userInterface) : IPluginConfigurationPage
{
    public string Title => "Fonts and Previews";
    public string Group => "Metadata";

    public Task OpenAsync(CancellationToken cancellationToken = default) =>
        userInterface?.AvailableConfigurationPages.TryGetValue("plugin:SkyCD.Plugin.Fonts/fonts.settings", out var page) == true
            ? page.OpenAsync(cancellationToken) : Task.CompletedTask;

    public Task<IPluginConfigurationPageInstance> CreatePageAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IPluginConfigurationPageInstance>(new Instance(storage));
    }

    private sealed class Instance : IPluginConfigurationPageInstance
    {
        private readonly IPluginSettingsCollection<FontSettingsRecord, string> storage;
        private readonly FontConfigurationEditor editor;
        private FontSettingsRecord saved;
        private FontConfigurationPage? view;

        internal Instance(IPluginSettingsCollection<FontSettingsRecord, string> storage)
        {
            this.storage = storage;
            editor = new FontConfigurationEditor(storage.Get().ToDictionary());
            saved = FontSettingsRecord.From(editor.BuildSettings());
        }

        public object Content => view ??= new FontConfigurationPage(editor);
        public bool IsChanged => saved != ReadSettings();
        public Task<bool> ValidateAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(true);
        }

        public Task CommitAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var current = ReadSettings();
            if (saved != current)
            {
                storage.Save(current);
                saved = current;
            }
            return Task.CompletedTask;
        }

        private FontSettingsRecord ReadSettings()
        {
            view?.UpdateDraft();
            return FontSettingsRecord.From(editor.BuildSettings());
        }
    }
}
