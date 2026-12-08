namespace AccessiblePlatinum.Core;

/// <summary>A supported ROM version: what to call it, and where things live in its memory and in its cartridge.</summary>
public sealed class RomVersion
{
    public RomVersion(MessageId gameName, MessageId languageName, string languageCode, AddressTable addresses, RomTable rom)
    {
        GameName = gameName;
        LanguageName = languageName;
        LanguageCode = languageCode;
        Addresses = addresses;
        Rom = rom;
    }

    public MessageId GameName { get; }

    public MessageId LanguageName { get; }

    /// <summary>The ROM's language, as a two-letter code.</summary>
    public string LanguageCode { get; }

    public AddressTable Addresses { get; }

    public RomTable Rom { get; }
}
