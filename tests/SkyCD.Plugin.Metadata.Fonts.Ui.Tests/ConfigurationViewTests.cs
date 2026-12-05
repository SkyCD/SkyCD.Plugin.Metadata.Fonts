using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using SkyCD.Plugin.Metadata.Fonts.Configuration;
using SkyCD.SDK.Capabilities.Configuration;
using Xunit;

namespace SkyCD.Plugin.Metadata.Fonts.Ui.Tests;

public sealed class ConfigurationViewTests
{
    [AvaloniaFact]
    public async Task AcceptReturnsTheEditedSetting()
    {
        var capability = new FontConfigurationPlugin();
        using var page = await capability.CreatePageAsync(new PluginConfigurationRequest
        {
            ConfigurationId = Assert.Single(capability.Configurations).ConfigurationId
        }, TestContext.Current.CancellationToken);

        var view = Assert.IsAssignableFrom<UserControl>(page.Content);
        view.FindControl<TextBox>("PreviewTextBox")!.Text = "Font edited";
        var result = await page.AcceptAsync(TestContext.Current.CancellationToken);

        Assert.True(result.Success, result.Error);
        Assert.Equal("Font edited", result.Settings["previewText"]);
    }
}
