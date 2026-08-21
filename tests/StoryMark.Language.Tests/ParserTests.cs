using StoryMark.Language;

namespace StoryMark.Language.Tests;

public class ParserTests
{
    [Fact]
    public void Test1()
    {
        //Arange
        Lexer lexer = new Lexer("pAR{This is a paragraph.}");
        var tokens = lexer.Tokenize();
        Parser parser = new Parser(tokens);

        //Act
        Document doc = parser.Parse();

        //Assert
        var paragraph = Assert.IsType<ParagraphNode>(Assert.Single(doc.BlockNodes));

        var text = Assert.IsType<TextNode>(paragraph.Children[0]);
        
        Assert.Equal("This is a paragraph.", text.Content);
    }

    [Fact]
    public void Test2()
    {
        //Arange
        Lexer lexer = new Lexer("pAR{This is a {b}bold{b} paragraph.}");
        var tokens = lexer.Tokenize();
        Parser parser = new Parser(tokens);

        //Act
        Document doc = parser.Parse();

        //Assert
        var paragraph = Assert.IsType<ParagraphNode>(Assert.Single(doc.BlockNodes));
        
        var bold = Assert.IsType<BoldNode>(paragraph.Children[1]);
        var text1 = Assert.IsType<TextNode>(paragraph.Children[0]);
        var text2 = Assert.IsType<TextNode>(paragraph.Children[2]);

        Assert.Equal("This is a ", text1.Content);
        Assert.Equal(" paragraph.", text2.Content);

        var boldText = Assert.IsType<TextNode>(bold.children[0]);
        Assert.Equal("bold", boldText.Content);
    }

    [Fact]
    public void Test3()
    {
        //Arange
        Lexer lexer = new Lexer("pAR{This is a {b}bold and {i}bold italic{i}{b} paragraph.}");
        var tokens = lexer.Tokenize();
        Parser parser = new Parser(tokens);

        //Act
        Document doc = parser.Parse();

        //Assert
        var paragraph = Assert.IsType<ParagraphNode>(Assert.Single(doc.BlockNodes));
        
        var bold = Assert.IsType<BoldNode>(paragraph.Children[1]);
        var text1 = Assert.IsType<TextNode>(paragraph.Children[0]);
        var text2 = Assert.IsType<TextNode>(paragraph.Children[2]);

        Assert.Equal("This is a ", text1.Content);
        Assert.Equal(" paragraph.", text2.Content);

        var boldOnlyText = Assert.IsType<TextNode>(bold.children[0]);
        Assert.Equal("bold and ", boldOnlyText.Content);

        var boldItalic = Assert.IsType<ItalicNode>(bold.children[1]);
        var boldItalicText = Assert.IsType<TextNode>(Assert.Single(boldItalic.children));

        Assert.Equal("bold italic", boldItalicText.Content);
    }

    [Fact]
    public void Test4()
    {
        //Arange
        Lexer lexer = new Lexer("H{This is a heading}\npAR{This is a {b}bold{b}, {b}{i}bold italic{i}{b} and {u}underlined{u} paragraph.}");
        var tokens = lexer.Tokenize();
        Parser parser = new Parser(tokens);

        //Act
        Document doc = parser.Parse();

        //Assert
        var heading = Assert.IsType<HeaderNode>(doc.BlockNodes[0]);
        var paragraph = Assert.IsType<ParagraphNode>(doc.BlockNodes[1]);

        var headingText = Assert.IsType<TextNode>(Assert.Single(heading.Children));
        Assert.Equal("This is a heading", headingText.Content);

        var text1 = Assert.IsType<TextNode>(paragraph.Children[0]);
        var bold = Assert.IsType<BoldNode>(paragraph.Children[1]);
        var text2 = Assert.IsType<TextNode>(paragraph.Children[2]);
        var boldItalic = Assert.IsType<BoldNode>(paragraph.Children[3]);
        var italic = Assert.IsType<ItalicNode>(Assert.Single(boldItalic.children));
        var text3 = Assert.IsType<TextNode>(paragraph.Children[4]);
        var underlined = Assert.IsType<UnderlineNode>(paragraph.Children[5]);
        var text4 = Assert.IsType<TextNode>(paragraph.Children[6]);

        Assert.Equal("This is a ", text1.Content);
        var boldText = Assert.IsType<TextNode>(Assert.Single(bold.children));
        Assert.Equal("bold", boldText.Content);
        Assert.Equal(", ", text2.Content);
        var boldItalicText = Assert.IsType<TextNode>(Assert.Single(italic.children));
        Assert.Equal("bold italic", boldItalicText.Content);
        Assert.Equal(" and ", text3.Content);
        var underlinedText = Assert.IsType<TextNode>(Assert.Single(underlined.children));
        Assert.Equal("underlined", underlinedText.Content);
        Assert.Equal(" paragraph.", text4.Content);
    }

    [Fact]
    public void Test5()
    {
        //Arrange
        var lexer = new Lexer("h{Some {i}italic{i} title}\n\tpar{This is a simple paragraph.}");
        var tokens = lexer.Tokenize();
        var parser = new Parser(tokens);
        
        //Act
        Document doc = parser.Parse();

        //Assert
        var header = Assert.IsType<HeaderNode>(doc.BlockNodes[0]);
        var paragraph = Assert.IsType<ParagraphNode>(doc.BlockNodes[1]);
        var paragraphText = Assert.IsType<TextNode>(Assert.Single(paragraph.Children));
        var headerText1 = Assert.IsType<TextNode>(header.Children[0]);
        var italicNode = Assert.IsType<ItalicNode>(header.Children[1]);
        var headerText2 = Assert.IsType<TextNode>(header.Children[2]);
        var italicText = Assert.IsType<TextNode>(Assert.Single(italicNode.children));

        Assert.Equal("Some ", headerText1.Content);
        Assert.Equal("italic", italicText.Content);
        Assert.Equal(" title", headerText2.Content);
        Assert.Equal("This is a simple paragraph.", paragraphText.Content);
    }
} 
