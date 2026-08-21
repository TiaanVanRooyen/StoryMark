using StoryMark.Language;

namespace StoryMark.Language.Tests;

public class LexerTests
{
    [Fact]
    public void Test1()
    {
        //Arange
        Lexer lexer = new Lexer("pAR{This is a paragraph.}");
        var testTokens = new List<Token>
        {
            new Token(TokenTypes.ParagraphMarker, null),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.Text, "This is a paragraph."),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.EOF, null)
        };

        //Act
        var tokens = lexer.Tokenize();

        //Assert
        Assert.Equal(tokens, testTokens);
    }

    [Fact]
    public void Test2()
    {
        //Arange
        Lexer lexer = new Lexer("Par{This is also a paragraph.}");
        var testTokens = new List<Token>
        {
            new Token(TokenTypes.ParagraphMarker, null),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.Text, "This is also a paragraph."),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.EOF, null)
        };

        //Act
        var tokens = lexer.Tokenize();

        //Assert
        Assert.Equal(tokens, testTokens);
    }

    [Fact]
    public void Test3()
    {
        //Arange
        Lexer lexer = new Lexer("h{This is a header.}");
        var testTokens = new List<Token>
        {
            new Token(TokenTypes.HeaderMarker, null),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.Text, "This is a header."),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.EOF, null)
        };

        //Act
        var tokens = lexer.Tokenize();

        //Assert
        Assert.Equal(tokens, testTokens);
    }

    [Fact]
    public void Test4()
    {
        //Arange
        Lexer lexer = new Lexer("      H{This is a header.}");
        var testTokens = new List<Token>
        {
            new Token(TokenTypes.HeaderMarker, null),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.Text, "This is a header."),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.EOF, null)
        };

        //Act
        var tokens = lexer.Tokenize();

        //Assert
        Assert.Equal(tokens, testTokens);
    }

    [Fact]
    public void Test5()
    {
        //Arange
        Lexer lexer = new Lexer("");
        var testTokens = new List<Token>
        {
            new Token(TokenTypes.EOF, null)
        };

        //Act
        var tokens = lexer.Tokenize();

        //Assert
        Assert.Equal(tokens, testTokens);
    }

    [Fact]
    public void Test6()
    {
        //Arange
        Lexer lexer = new Lexer("Farag{This is not a valid identifier}");
        var testTokens = new List<Token>
        {
            new Token(TokenTypes.InvalidIdentifier, null),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.Text, "This is not a valid identifier"),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.EOF, null)
        };

        //Act
        var tokens = lexer.Tokenize();

        //Assert
        Assert.Equal(tokens, testTokens);
    }

    [Fact]
    public void Test7()
    {
        //Arange
        Lexer lexer = new Lexer("par{This paragraph has {b}bold{b} text.}");
        var testTokens = new List<Token>
        {
            new Token(TokenTypes.ParagraphMarker, null),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.Text, "This paragraph has "),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.BoldFormatMarker, null),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.Text, "bold"),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.BoldFormatMarker, null),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.Text, " text."),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.EOF, null)
        };

        //Act
        var tokens = lexer.Tokenize();

        //Assert
        Assert.Equal(tokens, testTokens);
    }
    
    [Fact]
    public void Test8()
    {
        //Arange
        Lexer lexer = new Lexer("par{This paragraph has {i}italic{i} text.}");
        var testTokens = new List<Token>
        {
            new Token(TokenTypes.ParagraphMarker, null),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.Text, "This paragraph has "),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.ItalicFormatMarker, null),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.Text, "italic"),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.ItalicFormatMarker, null),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.Text, " text."),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.EOF, null)
        };

        //Act
        var tokens = lexer.Tokenize();

        //Assert
        Assert.Equal(tokens, testTokens);
    }
    
    [Fact]
    public void Test9()
    {
        //Arange
        Lexer lexer = new Lexer("par{This paragraph has {u}underlined{u} text.}");
        var testTokens = new List<Token>
        {
            new Token(TokenTypes.ParagraphMarker, null),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.Text, "This paragraph has "),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.UnderlineFormatMarker, null),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.Text, "underlined"),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.UnderlineFormatMarker, null),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.Text, " text."),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.EOF, null)
        };

        //Act
        var tokens = lexer.Tokenize();

        //Assert
        Assert.Equal(tokens, testTokens);
    }

    [Fact]
    public void Test10()
    {
        //Arange
        Lexer lexer = new Lexer("par{This paragraph has {b}bold{b} and {u}underlined{u} text.}");
        var testTokens = new List<Token>
        {
            new Token(TokenTypes.ParagraphMarker, null),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.Text, "This paragraph has "),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.BoldFormatMarker, null),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.Text, "bold"),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.BoldFormatMarker, null),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.Text, " and "),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.UnderlineFormatMarker, null),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.Text, "underlined"),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.UnderlineFormatMarker, null),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.Text, " text."),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.EOF, null)
        };

        //Act
        var tokens = lexer.Tokenize();

        //Assert
        Assert.Equal(tokens, testTokens);
    }    

    [Fact]
    public void Test11()
    {
        //Arange
        Lexer lexer = new Lexer("par{This paragraph has {b}bold{b}, {b}{u}bold underlined{u}{b} and {i}italic{i} text.}");
        var testTokens = new List<Token>
        {
            new Token(TokenTypes.ParagraphMarker, null),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.Text, "This paragraph has "),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.BoldFormatMarker, null),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.Text, "bold"),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.BoldFormatMarker, null),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.Text, ", "),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.BoldFormatMarker, null),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.UnderlineFormatMarker, null),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.Text, "bold underlined"),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.UnderlineFormatMarker, null),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.BoldFormatMarker, null),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.Text, " and "),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.ItalicFormatMarker, null),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.Text, "italic"),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.ItalicFormatMarker, null),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.Text, " text."),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.EOF, null)
        };

        //Act
        var tokens = lexer.Tokenize();

        //Assert
        Assert.Equal(tokens, testTokens);
    }   

    [Fact]
    public void Test12()
    {
        //Arange
        Lexer lexer = new Lexer("h{This is a heading}\np{This paragraph has {u}underlined{u} text.}");
        var testTokens = new List<Token>
        {
            new Token(TokenTypes.HeaderMarker, null),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.Text, "This is a heading"),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.InvalidIdentifier, null),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.Text, "This paragraph has "),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.UnderlineFormatMarker, null),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.Text, "underlined"),
            new Token(TokenTypes.LeftBrace, null),
            new Token(TokenTypes.UnderlineFormatMarker, null),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.Text, " text."),
            new Token(TokenTypes.RightBrace, null),
            new Token(TokenTypes.EOF, null)
        };

        //Act
        var tokens = lexer.Tokenize();

        //Assert
        Assert.Equal(tokens, testTokens);
    }   
}
