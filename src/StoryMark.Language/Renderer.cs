using System.Text;
using System.Net;

namespace StoryMark.Language;
public class Renderer
{
    private Document Doc;
    private string RenderSafeText(TextNode node)
    {
        return WebUtility.HtmlEncode(node.Content);
    }

    private string RenderHeaderElement(HeaderNode headerNode)
    {
        return $"<h2>{RenderInlineHtml(headerNode.Children)}</h2>";
    }

    private string RenderParagraphElement(ParagraphNode paragraphNode)
    {
        return $"<p>{RenderInlineHtml(paragraphNode.Children)}</p>";
    }

    private string RenderBoldElement(BoldNode boldNode)
    {
        return $"<strong>{RenderInlineHtml(boldNode.children)}</strong>";
    }

    private string RenderItalicElement(ItalicNode italicNode)
    {
        return $"<em>{RenderInlineHtml(italicNode.children)}</em>";
    }

    private string RenderUnderlinedElement(UnderlineNode underlineNode)
    {
        return $"<u>{RenderInlineHtml(underlineNode.children)}</u>";
    }
    private string RenderInlineHtml(IReadOnlyList<InlineNode> inlineNodes)
    {
        StringBuilder sb = new StringBuilder();
        
        foreach (var node in inlineNodes)
        {
            if (node is TextNode textNode)
            {
                sb.Append(RenderSafeText(textNode));
            }
            else if (node is BoldNode boldNode)
            {
                sb.Append(RenderBoldElement(boldNode));
            }
            else if (node is ItalicNode italicNode)
            {
                sb.Append(RenderItalicElement(italicNode));
            }
            else if (node is UnderlineNode underlineNode)
            {
                sb.Append(RenderUnderlinedElement(underlineNode));
            }
        }

        return sb.ToString();
    }

    public Renderer(Document doc)
    {
        Doc = doc;
    }

    public string RenderHtml()
    {
        StringBuilder sb = new StringBuilder();

        foreach(var block in Doc.BlockNodes)
        {
            if (block is HeaderNode)
            {
                sb.Append(RenderHeaderElement((HeaderNode)block));
            }
            else if (block is ParagraphNode)
            {
                sb.Append(RenderParagraphElement((ParagraphNode)block));
            }
        }

        return sb.ToString();
    }
}