namespace SkyCD.Plugin.Metadata.Fonts.Exceptions;

public sealed class FontShortHeaderException()
    : FontFormatException("the file is too short to be a font");
