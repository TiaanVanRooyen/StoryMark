namespace StoryMark.Language;
public enum TokenTypes
{
    LeftBrace,
    RightBrace,
    HeaderMarker,
    ParagraphMarker,
    BoldFormatMarker,
    ItalicFormatMarker,
    UnderlineFormatMarker,
    Text,
    IllegalCharacter,
    InvalidIdentifier,
    EOF,
}

public record Token
(
    TokenTypes TokenType,
    string? Value
);
