namespace StoryMark.Language;
public class Parser
{
    private readonly List<Token> tokens;
    private int position;
    public Parser(List<Token> _tokens)
    {
        tokens = _tokens;
    }

    private Token PeekToken()
    {
        if (position < tokens.Count)
            return tokens[position];
        else return new Token(TokenTypes.EOF, null);
    }

    private Token ReadToken()
    {
        var token = PeekToken();
        if (token.TokenType != TokenTypes.EOF)
        {
            position++;
        }
        return token;
    }

    private void ConsumeToken(TokenTypes expectedType)
    {
        Token token = ReadToken();
        if (token.TokenType != expectedType)
        {
            throw new Exception($"Syntax Error: Expected {expectedType} but found {token.TokenType} instead.");
        }
    }

    //Auxiliary method to look ahead and check if the next format marker token is the type we want.
    private bool IsClosingTag(TokenTypes closingTagType)
    {
        if (position + 1 < tokens.Count)
        {
            return tokens[position + 1].TokenType == closingTagType;
        }
        return false;
    }

    private List<InlineNode> ParseListUntilToggle(TokenTypes formatMarketTypeToTerminateOn)
    {
        List<InlineNode> nodes = new List<InlineNode>();

        while (true)
        {
            Token current = PeekToken();
            
            if (current.TokenType == TokenTypes.EOF)
            {
                break;
            }

            if (current.TokenType == TokenTypes.LeftBrace && IsClosingTag(formatMarketTypeToTerminateOn))
            {
                break;
            }

            if (current.TokenType == TokenTypes.LeftBrace)
            {
                nodes.Add(ParseFormatGroup());
            }
            else if (current.TokenType == TokenTypes.Text)
            {
                Token textToken = ReadToken();
                nodes.Add(new TextNode(textToken.Value!));
            }
            else
            {
                ReadToken();
            }
        }

        return nodes;
    }

    private InlineNode ParseFormatGroup()
    {
        ConsumeToken(TokenTypes.LeftBrace);
        Token formatMarker = ReadToken();
        ConsumeToken(TokenTypes.RightBrace);

        List<InlineNode> children = ParseListUntilToggle(formatMarker.TokenType);

        ConsumeToken(TokenTypes.LeftBrace);
        ReadToken();
        ConsumeToken(TokenTypes.RightBrace);

        return formatMarker.TokenType switch
        {
            TokenTypes.BoldFormatMarker => new BoldNode(children),
            TokenTypes.ItalicFormatMarker => new ItalicNode(children),
            TokenTypes.UnderlineFormatMarker => new UnderlineNode(children),
            _ => throw new Exception($"Unknown format marker recieved: {formatMarker.TokenType}")
        };
    }

    private List<InlineNode> ParseInlineList(bool stopOnRightBrace)
    {
        List<InlineNode> inlineNodes = new List<InlineNode>();

        while (true)
        {
            var next = PeekToken();

            if (next.TokenType == TokenTypes.EOF)
            {
                break;
            }
            if (stopOnRightBrace == true && next.TokenType == TokenTypes.RightBrace)
            {
                //We break out of the loop so the parent node can consume the right brace.
                break;
            }
            if (next.TokenType == TokenTypes.LeftBrace)
            {
                InlineNode formatGroup = ParseFormatGroup();
                inlineNodes.Add(formatGroup);
            }
            else if (next.TokenType == TokenTypes.Text)
            {
                inlineNodes.Add(new TextNode(next.Value!));
                ReadToken();
            }
            else
            {
                //Safety net: we skip unknown token to prevent infinite loops
                ReadToken();
            }
        }

        return inlineNodes;
    }

    private BlockNode ParseBlock()
    {
        Token current = PeekToken();

        if (current.TokenType == TokenTypes.ParagraphMarker)
        {
            ReadToken();
            ConsumeToken(TokenTypes.LeftBrace);

            List<InlineNode> children = ParseInlineList(true);
            
            ConsumeToken(TokenTypes.RightBrace);
            return new ParagraphNode(children);
        }
        else if (current.TokenType == TokenTypes.HeaderMarker)
        {
            ReadToken();
            ConsumeToken(TokenTypes.LeftBrace);

            List<InlineNode> children = ParseInlineList(true);

            ConsumeToken(TokenTypes.RightBrace);
            return new HeaderNode(children);
        }

        throw new Exception($"Syntax Error: Unexpected block level token {current.TokenType}");
    }

    public Document Parse()
    {
        var blocks = new List<BlockNode>();

        while (PeekToken().TokenType != TokenTypes.EOF)
        {
            var block = ParseBlock();
            blocks.Add(block);
        }

        return new Document(blocks);
    }
}