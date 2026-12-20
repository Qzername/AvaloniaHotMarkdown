using Avalonia.Controls.Documents;
using Markdig.Syntax.Inlines;
using AvaloniaInline = Avalonia.Controls.Documents;

namespace AvaloniaHotMarkdown.MarkdownParsing.InlineHandlers.Implementations;

internal class LineBreakInlineHandler : InlineHandler<LineBreakInline>
{
    public override AvaloniaInline.Inline[] Parse(LineBreakInline inline, CaretInformation caretInformation)
    {
        return [new LineBreak()];
    }
}
