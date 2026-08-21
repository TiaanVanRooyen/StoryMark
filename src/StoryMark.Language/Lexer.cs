using System.Text;

namespace StoryMark.Language;
public class Lexer
{
    private int cursor;
    private string source;
    private bool readingContent;

    private readonly Dictionary<string, TokenTypes> keywords = new Dictionary<string, TokenTypes>
    {
        {"par", TokenTypes.ParagraphMarker},
        {"h", TokenTypes.HeaderMarker},
        {"b", TokenTypes.BoldFormatMarker},
        {"i", TokenTypes.ItalicFormatMarker},
        {"u", TokenTypes.UnderlineFormatMarker}
        
    };

    public Lexer(string _inputString)
    {
        cursor = 0;
        source = _inputString;
    }

    private char CurrentChar()
    {
        if (cursor >= source.Length) return '\0';
        return source[cursor];
    }

    private void Next()
    {
        cursor++;
    }

    private void SkipWhiteSpace()
    {
        while(char.IsWhiteSpace(CurrentChar()) && (CurrentChar() != '\0')) Next();
    }

    private string ReadContent()
    {
        StringBuilder sb = new StringBuilder();

        while(CurrentChar() != '\0' && CurrentChar() != '{' && CurrentChar() != '}')
        {
            sb.Append(CurrentChar());
            Next();
        }

        return sb.ToString();
    }

    private string ReadIdentifier()
    {
        StringBuilder sb = new StringBuilder();

        while(CurrentChar() != '\0' && char.IsLetterOrDigit(CurrentChar()) && CurrentChar() != '{' && CurrentChar() != '}')
        {
            sb.Append(CurrentChar());
            Next();
        }

        return sb.ToString();
    }

    private Token ReadNextToken()
    {
        if (readingContent == false) SkipWhiteSpace();

        if (readingContent == false && char.IsLetterOrDigit(CurrentChar())) //We are reading identifiers
        {
            string identifier = ReadIdentifier().ToLower();

            
            var tokenType = keywords.ContainsKey(identifier) ? keywords[identifier] : TokenTypes.InvalidIdentifier;
            return new Token(tokenType, null);
        }
        else if (readingContent == true && char.IsAscii(CurrentChar()) && CurrentChar() != '{' && CurrentChar() != '}') //We are reading content
        {
            string content = ReadContent();

            return new Token(TokenTypes.Text, content);
        }
        else if (CurrentChar() == '{')
        {
            readingContent = !readingContent;
            Next();
            return new Token(TokenTypes.LeftBrace, null);
        }
        else if (CurrentChar() == '}')
        {
            readingContent = !readingContent;
            Next();
            return new Token(TokenTypes.RightBrace, null);
        }
        else if (CurrentChar() == '\0')
        {
            return new Token(TokenTypes.EOF, null);
        }
        else
        {
            //Safety net: we proceed to the next character so as to prevent an infinite loop.
            Next();
            return new Token(TokenTypes.IllegalCharacter, null);
        }
        
    }

    public List<Token> Tokenize()
    {
        List<Token> tokens = new List<Token>();

        while (true)
        {
            Token token = ReadNextToken();
            tokens.Add(token);

            if (token.TokenType == TokenTypes.EOF) break;
        }

        return tokens;
    }
}
