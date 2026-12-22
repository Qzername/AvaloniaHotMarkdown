using Avalonia.Controls.Documents;
using Avalonia.Media;
using Markdig.Syntax.Inlines;
using AvaloniaInline = Avalonia.Controls.Documents;

namespace AvaloniaHotMarkdown.MarkdownParsing.InlineHandlers.Implementations;

internal class CodeInlineHandler : InlineHandler<CodeInline>
{
    static readonly FontFamily CodeFontFamily = new("Consolas, Courier New, monospace");
    static readonly IBrush CodeBackgroundBrush = Brushes.LightGray;

    public override AvaloniaInline.Inline[] Parse(CodeInline inline, CaretInformation caretInformation)
    {
        var codeText = inline.Content.ToString();
        var spanStart = inline.Span.Start + inline.DelimiterCount;

        bool hasSelection = caretInformation.SelectionInformation is { } selection &&
            IsSelectionWithinSpan(inline.Span, selection.StartIndex, selection.EndIndex);

        if (IsCaretWithinSpan(inline.Span, caretInformation.CaretIndex) || hasSelection)
        {
            string prefixSuffix = new(inline.Delimiter, inline.DelimiterCount);
            codeText = $"{prefixSuffix}{codeText}{prefixSuffix}";
            spanStart = inline.Span.Start;
        }

        if (!hasSelection)
            return [CreateCodeRun(codeText, CodeBackgroundBrush)];

        int selectionInformationStartIndex = caretInformation.SelectionInformation!.Value.StartIndex;
        int selectionInformationEndIndex = caretInformation.SelectionInformation!.Value.EndIndex;

        int selectionStart = Math.Min(selectionInformationStartIndex, selectionInformationEndIndex);
        int selectionEnd = Math.Max(selectionInformationStartIndex, selectionInformationEndIndex);

        int localStart = Math.Clamp(selectionStart - spanStart, 0, codeText.Length);
        int localEnd = Math.Clamp(selectionEnd - spanStart + 1, localStart, codeText.Length);

        List<AvaloniaInline.Inline> runs = [];

        if (localStart > 0)
            runs.Add(CreateCodeRun(codeText[..localStart], CodeBackgroundBrush));

        if (localEnd > localStart)
            runs.Add(CreateCodeRun(codeText[localStart..localEnd], SelectionBackgroundBrush)); 

        if (localEnd < codeText.Length)
            runs.Add(CreateCodeRun(codeText[localEnd..], CodeBackgroundBrush));

        return runs.Count > 0 ? [.. runs] : [CreateCodeRun(codeText, CodeBackgroundBrush)];
    }

    private static Run CreateCodeRun(string text, IBrush background) =>
        new(text)
        {
            FontFamily = CodeFontFamily,
            Background = background,
        };
}