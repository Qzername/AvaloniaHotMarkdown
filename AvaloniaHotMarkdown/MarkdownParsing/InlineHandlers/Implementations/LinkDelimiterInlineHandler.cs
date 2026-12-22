using Avalonia.Controls.Documents;
using Markdig.Syntax.Inlines;
using AvaloniaInlines = Avalonia.Controls.Documents;

namespace AvaloniaHotMarkdown.MarkdownParsing.InlineHandlers.Implementations;

internal class LinkDelimiterInlineHandler : InlineHandler<LinkDelimiterInline>
{
    public override AvaloniaInlines.Inline[] Parse(LinkDelimiterInline inline, CaretInformation caretInformation)
    {
        return [new Run() {
            Text = inline.Type == DelimiterType.Open ? "[" : "]"
        }];
    }
}
