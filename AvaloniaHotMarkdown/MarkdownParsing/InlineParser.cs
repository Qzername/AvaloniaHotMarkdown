using AvaloniaHotMarkdown.Controls;
using AvaloniaHotMarkdown.MarkdownParsing.InlineHandlers;
using AvaloniaHotMarkdown.MarkdownParsing.InlineHandlers.Implementations;
using Markdig.Syntax.Inlines;
using System.Diagnostics;
using AvaloniaInline = Avalonia.Controls.Documents;

namespace AvaloniaHotMarkdown.MarkdownParsing;

public static class InlineParser
{
    readonly static InlineHandlerBase[] handlers = [
        new LiteralInlineHandler(),
        new EmphasisInlineHandler(),
        new CodeInlineHandler(),
        new TaskListInlineHandler(),
        new LineBreakInlineHandler(),
        new LinkInlineHandler(),
    ];

    public static CaretSelectableTextBlock ParseContainer(ContainerInline containerInline, CaretInformation caretInformation, TextBlockClickedCallback textBlockClickedCallback)
    {
        List<AvaloniaInline.Inline> inlines = new();

        foreach (var inline in containerInline)
        {
            if (inline is null)
                continue;

            if (inline is LineBreakInline && inline.NextSibling is null)
                continue;

            inlines.AddRange(ParseInline(inline, caretInformation));
        }

        return new CaretSelectableTextBlock(textBlockClickedCallback, containerInline.Span)
        {
            Inlines = [.. inlines],
        };
    }

    public static AvaloniaInline.Inline[] ParseInline(Inline inline, CaretInformation caretInformation) => FindHandler(inline).Parse(inline, caretInformation);

    static InlineHandlerBase FindHandler(Inline inline)
    {
        Debug.WriteLine(inline.GetType().FullName);

        return handlers.Single(x => x.CanHandle(inline));
    }
}