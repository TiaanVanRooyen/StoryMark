using StoryMark.Language;

namespace StoryMark.Language.Tests;

public class RenderTests
{
    [Fact]
    public void Test1()
    {
        //Arange
        Lexer lexer = new Lexer("pAR{This is a paragraph.}");
        var tokens = lexer.Tokenize();
        Parser parser = new Parser(tokens);
        Document doc = parser.Parse();
        var Renderer = new Renderer(doc);

        //Act
        string html = Renderer.RenderHtml();

        //Assert
        Assert.Equal("<p>This is a paragraph.</p>", html);
    }

    [Fact]
    public void Test2()
    {
        //Arange
        Lexer lexer = new Lexer("h{Header}\npar{This is a {b}bold{b} paragraph.}");
        var tokens = lexer.Tokenize();
        Parser parser = new Parser(tokens);
        Document doc = parser.Parse();
        var Renderer = new Renderer(doc);

        //Act
        string html = Renderer.RenderHtml();

        //Assert
        Assert.Equal("<h2>Header</h2><p>This is a <strong>bold</strong> paragraph.</p>", html);
    }

    [Fact]
    public void Test3()
    {
        //Arange
        Lexer lexer = new Lexer("h{Header}\npar{This is a {b}bold and {i}bold italic{i}{b} paragraph.}");
        var tokens = lexer.Tokenize();
        Parser parser = new Parser(tokens);
        Document doc = parser.Parse();
        var Renderer = new Renderer(doc);

        //Act
        string html = Renderer.RenderHtml();

        //Assert
        Assert.Equal("<h2>Header</h2><p>This is a <strong>bold and <em>bold italic</em></strong> paragraph.</p>", html);
    }
} 
