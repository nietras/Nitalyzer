using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace Nitalyzer;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class EmptyLineAfterBraceInMethodAnalyzer : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new(
        DiagnosticIds.EmptyLineAfterBrace,
        "Remove blank lines after braces",
        "Remove blank line after brace",
        "Nitalyzer",
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true);
    static readonly ImmutableArray<DiagnosticDescriptor> SupportedRules =
        ImmutableArray.Create(Rule);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        SupportedRules;

    public override void Initialize(AnalysisContext context)
    {
        if (context is null)
        {
            throw new ArgumentNullException(nameof(context));
        }

        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(AnalyzeMethod, SyntaxKind.MethodDeclaration);
    }

    static void AnalyzeMethod(SyntaxNodeAnalysisContext context)
    {
        var method = (MethodDeclarationSyntax)context.Node;
        if (method.Body is not { } body)
        {
            return;
        }

        var sourceText = body.SyntaxTree.GetText(context.CancellationToken);
        foreach (var token in body.DescendantTokens())
        {
            if (token == body.CloseBraceToken
                || !IsBrace(token)
                || !IsOnlyTokenOnLine(token, sourceText))
            {
                continue;
            }

            if (TryGetBlankLineLocation(
                token,
                sourceText,
                body.SyntaxTree,
                out var location))
            {
                context.ReportDiagnostic(Diagnostic.Create(Rule, location));
            }
        }
    }

    static bool IsBrace(SyntaxToken token) =>
        token.IsKind(SyntaxKind.OpenBraceToken)
        || token.IsKind(SyntaxKind.CloseBraceToken);

    static bool IsOnlyTokenOnLine(SyntaxToken token, SourceText sourceText)
    {
        var line = sourceText.Lines.GetLineFromPosition(token.SpanStart);
        var previousToken = token.GetPreviousToken();
        var nextToken = token.GetNextToken();
        var isFirstTokenOnLine =
            previousToken.RawKind == 0
            || previousToken.Span.End <= line.Start;
        var isLastTokenOnLine =
            nextToken.RawKind == 0
            || nextToken.SpanStart >= line.End;
        return isFirstTokenOnLine && isLastTokenOnLine;
    }

    static bool TryGetBlankLineLocation(
        SyntaxToken brace,
        SourceText sourceText,
        SyntaxTree syntaxTree,
        out Location location)
    {
        var line = sourceText.Lines.GetLineFromPosition(brace.SpanStart);
        var blankLineNumber = line.LineNumber + 1;
        if (blankLineNumber >= sourceText.Lines.Count)
        {
            location = Location.None;
            return false;
        }

        var blankLine = sourceText.Lines[blankLineNumber];
        if (!IsBlankLine(sourceText, blankLine))
        {
            location = Location.None;
            return false;
        }

        location = Location.Create(syntaxTree, blankLine.SpanIncludingLineBreak);
        return true;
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
