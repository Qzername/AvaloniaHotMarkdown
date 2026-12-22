using Avalonia.Controls.Documents;
using Avalonia.Media;
using Markdig.Syntax.Inlines;
using AvaloniaInlines = Avalonia.Controls.Documents;

namespace AvaloniaHotMarkdown.MarkdownParsing.InlineHandlers.Implementations;

internal class EmphasisInlineHandler : InlineHandler<EmphasisInline>
{
    public override AvaloniaInlines.Inline[] Parse(EmphasisInline inline, CaretInformation caretInformation)
    {
        List<AvaloniaInlines.Inline> inlines = new();

        // Get the first child only (emphasis typically contains a single container with all the content)
        var firstChild = inline.FirstOrDefault();

        if (firstChild is null)
            return inlines.ToArray();

        bool hasSelection = caretInformation.SelectionInformation is { } selection &&
            IsSelectionWithinSpan(inline.Span, selection.StartIndex, selection.EndIndex);
        bool showDelimiters = IsCaretWithinSpan(inline.Span, caretInformation.CaretIndex) || hasSelection;

        var parsedInlines = InlineParser.ParseInline(firstChild, caretInformation);

        foreach (var parsedInline in parsedInlines)
        {
            // Only Run elements can have styling applied
            if (parsedInline is Run run)
                ApplyEmphasisStyling(run, inline);

            inlines.Add(parsedInline);
        }

        if (showDelimiters)
        {
            string prefixSuffix = new(inline.DelimiterChar, inline.DelimiterCount);

            if (hasSelection)
            {
                var activeSelection = caretInformation.SelectionInformation!.Value;
        
                int selectionStart = Math.Min(activeSelection.StartIndex, activeSelection.EndIndex);
                int selectionEnd = Math.Max(activeSelection.StartIndex, activeSelection.EndIndex);

                int prefixStart = inline.Span.Start;
                int suffixStart = inline.Span.End - inline.DelimiterCount + 1;

                var prefixRuns = CreateDelimiterRuns(prefixSuffix, prefixStart, selectionStart, selectionEnd, inline);
                var suffixRuns = CreateDelimiterRuns(prefixSuffix, suffixStart, selectionStart, selectionEnd, inline);

                inlines = [.. prefixRuns, .. inlines, .. suffixRuns];
            }
            else
            {
                Run prefixSuffixRun = new() { Text = prefixSuffix };
                ApplyEmphasisStyling(prefixSuffixRun, inline);
                inlines = [prefixSuffixRun, .. inlines, prefixSuffixRun];
            }
        }
        else
            caretInformation.CaretIndex -= inline.DelimiterCount * 2; //two because of left and right side

        return inlines.ToArray();
    }

    List<AvaloniaInlines.Inline> CreateDelimiterRuns(
        string delimiters,
        int spanStart,
        int selectionStart,
        int selectionEnd,
        EmphasisInline emphasis)
    {
        int localStart = Math.Clamp(selectionStart - spanStart, 0, delimiters.Length);
        int localEnd = Math.Clamp(selectionEnd - spanStart + 1, localStart, delimiters.Length);

        List<AvaloniaInlines.Inline> runs = [];

        if (localStart > 0)
        {
            var r = new Run { Text = delimiters[..localStart] };
            
            ApplyEmphasisStyling(r, emphasis);
            
            runs.Add(r);
        }

        if (localEnd > localStart)
        {
            var r = new Run 
            { 
                Text = delimiters[localStart..localEnd], 
                Background = SelectionBackgroundBrush 
            };

            ApplyEmphasisStyling(r, emphasis);
            
            runs.Add(r);
        }

        if (localEnd < delimiters.Length)
        {
            var r = new Run { Text = delimiters[localEnd..] };
            
            ApplyEmphasisStyling(r, emphasis);
            
            runs.Add(r);
        }

        return runs.Count > 0 ? runs : [CreateStyledRun(delimiters, emphasis)];
    }

    private Run CreateStyledRun(string text, EmphasisInline emphasis)
    {
        var run = new Run { Text = text };
        ApplyEmphasisStyling(run, emphasis);
        return run;
    }

    private void ApplyEmphasisStyling(Run run, EmphasisInline emphasis)
    {
        if (emphasis.DelimiterChar == '~')
        {
            run.TextDecorations = TextDecorations.Strikethrough;
            return;
        }

        if (emphasis.DelimiterCount == 1)
            run.FontStyle = FontStyle.Italic;
        else if (emphasis.DelimiterCount == 2)
            run.FontWeight = FontWeight.Bold;
        else if (emphasis.DelimiterCount >= 3)
        {
            run.FontWeight = FontWeight.Bold;
            run.FontStyle = FontStyle.Italic;
        }
    }
}