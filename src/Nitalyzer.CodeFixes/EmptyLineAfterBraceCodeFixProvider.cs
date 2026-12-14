using System.Collections.Immutable;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Text;

namespace Nitalyzer;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(EmptyLineAfterBraceCodeFixProvider))]
[Shared]
public sealed class EmptyLineAfterBraceCodeFixProvider : CodeFixProvider
{
    const string Title = "Remove blank line after brace";
    static readonly ImmutableArray<string> FixableIds =
        ImmutableArray.Create(DiagnosticIds.EmptyLineAfterBrace);

    public override ImmutableArray<string> FixableDiagnosticIds =>
        FixableIds;

    public override FixAllProvider GetFixAllProvider() =>
        WellKnownFixAllProviders.BatchFixer;

    public override Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        foreach (var diagnostic in context.Diagnostics)
        {
            context.RegisterCodeFix(
                CodeAction.Create(
                    Title,
                    cancellationToken => RemoveBlankLinesAsync(
                        context.Document,
                        diagnostic,
                        cancellationToken),
                    Title),
                diagnostic);
        }

        return Task.CompletedTask;
    }

    static async Task<Document> RemoveBlankLinesAsync(
        Document document,
        Diagnostic diagnostic,
        CancellationToken cancellationToken)
    {
        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var line = sourceText.Lines.GetLineFromPosition(
            diagnostic.Location.SourceSpan.Start);
        var lastBlankLine = line;
        while (lastBlankLine.LineNumber + 1 < sourceText.Lines.Count)
        {
            var nextLine = sourceText.Lines[lastBlankLine.LineNumber + 1];
            if (!IsBlankLine(sourceText, nextLine))
            {
                break;
            }

            lastBlankLine = nextLine;
        }

        var span = TextSpan.FromBounds(
            line.Start,
            lastBlankLine.EndIncludingLineBreak);
        var updatedText = sourceText.WithChanges(new TextChange(span, string.Empty));
        return document.WithText(updatedText);
    }

    static bool IsBlankLine(SourceText sourceText, TextLine line)
    {
        for (var position = line.Start; position < line.End; position++)
        {
            if (!char.IsWhiteSpace(sourceText[position]))
            {
                return false;
            }
        }

        return true;
    }
}
