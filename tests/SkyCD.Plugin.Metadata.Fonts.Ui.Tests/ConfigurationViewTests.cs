using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using SkyCD.Plugin.Metadata.Fonts.Configuration;
using SkyCD.Plugin.Metadata.Fonts.Models;
using SkyCD.TestSupport;
using Xunit;

namespace SkyCD.Plugin.Metadata.Fonts.Ui.Tests;

public sealed class ConfigurationViewTests
{
    [AvaloniaFact]
    public async Task AcceptReturnsTheEditedSetting()
    {
        var database = new InMemoryPluginSettingsStorage();
        var storage = database.GetSettingsCollection<FontSettingsRecord, string>();
        var capability = new FontConfigurationPlugin(database);
        using var page = await Assert.Single(capability.ConfigurationPages).Value.CreatePageAsync(TestContext.Current.CancellationToken);

        var view = Assert.IsAssignableFrom<UserControl>(page.Content);
        view.FindControl<TextBox>("PreviewTextBox")!.Text = "Font edited";
        Assert.True(page.IsChanged);
        Assert.True(await page.ValidateAsync(TestContext.Current.CancellationToken));
        await page.CommitAsync(TestContext.Current.CancellationToken);
        Assert.False(page.IsChanged);

        Assert.Equal("Font edited", storage.Get().PreviewText);
    }
}
