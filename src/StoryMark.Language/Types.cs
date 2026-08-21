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

//Definitions for Node types
public record Document(IReadOnlyList<BlockNode> BlockNodes);
public abstract record BlockNode();
public abstract record InlineNode();

public record HeaderNode(IReadOnlyList<InlineNode> Children) : BlockNode();
public record ParagraphNode(IReadOnlyList<InlineNode> Children) : BlockNode();

public record TextNode(string Content) : InlineNode();
public record BoldNode(IReadOnlyList<InlineNode> children) : InlineNode();
public record ItalicNode(IReadOnlyList<InlineNode> children) : InlineNode();
public record UnderlineNode(IReadOnlyList<InlineNode> children) : InlineNode();