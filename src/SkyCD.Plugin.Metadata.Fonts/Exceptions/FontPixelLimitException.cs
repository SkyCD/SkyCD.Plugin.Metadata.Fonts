namespace SkyCD.Plugin.Metadata.Fonts.Exceptions;

public sealed class FontPixelLimitException()
    : FontPreviewException("the preview exceeds the pixel limit");
