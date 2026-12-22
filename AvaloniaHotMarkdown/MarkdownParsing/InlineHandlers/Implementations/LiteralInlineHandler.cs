using Avalonia.Controls.Documents;
using Avalonia.Media;
using Markdig.Syntax.Inlines;
using AvaloniaInline = Avalonia.Controls.Documents;

namespace AvaloniaHotMarkdown.MarkdownParsing.InlineHandlers.Implementations;

internal class LiteralInlineHandler : InlineHandler<LiteralInline>
{
    public override AvaloniaInline.Inline[] Parse(LiteralInline literal, CaretInformation caretInformation)
    {
        string text = literal.Content.ToString();

        if (caretInformation.SelectionInformation is not { } selection ||
            !IsSelectionWithinSpan(literal.Span, selection.StartIndex, selection.EndIndex))
            return [new Run { Text = text }];

        int selectionStart = Math.Min(selection.StartIndex, selection.EndIndex);
        int selectionEnd = Math.Max(selection.StartIndex, selection.EndIndex);

        int spanStart = literal.Span.Start;
        int localStart = Math.Clamp(selectionStart - spanStart, 0, text.Length);
        int localEnd = Math.Clamp(selectionEnd - spanStart + 1, localStart, text.Length);

        List<AvaloniaInline.Inline> runs = [];

        if (localStart > 0)
            runs.Add(new Run { Text = text[..localStart] });

        if (localEnd > localStart)
        {
            runs.Add(new Run
            {
                Text = text[localStart..localEnd],
                Background = Brushes.LightBlue, // TODO: make it customizable
            });
        }

        if (localEnd < text.Length)
            runs.Add(new Run { Text = text[localEnd..] });

        return runs.Count > 0 ? [.. runs] : [new Run { Text = text }];
    }
}