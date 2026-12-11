namespace SkyCD.Plugin.Metadata.Fonts.Exceptions;

public sealed class FontMissingNameTableException()
    : FontFormatException("no readable name table was found");
