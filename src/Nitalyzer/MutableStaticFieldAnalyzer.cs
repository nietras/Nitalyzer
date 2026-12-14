using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Nitalyzer;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MutableStaticFieldAnalyzer : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new(
        DiagnosticIds.MutableStaticField,
        "Avoid mutable static fields",
        "Static field '{0}' is a global mutable field; {1} or use instance state",
        "Nitalyzer",
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        if (context is null)
        {
            throw new ArgumentNullException(nameof(context));
        }

        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSymbolAction(AnalyzeField, SymbolKind.Field);
    }

    static void AnalyzeField(SymbolAnalysisContext context)
    {
        var field = (IFieldSymbol)context.Symbol;
        if (!field.IsStatic || field.IsConst || field.IsReadOnly || field.IsImplicitlyDeclared)
        {
            return;
        }

        foreach (var location in field.Locations)
        {
            if (location.IsInSource)
            {
                var fixSuggestion = CanBeConst(field.Type)
                    ? "make it const or static readonly"
                    : "make it static readonly";
                context.ReportDiagnostic(Diagnostic.Create(
                    Rule,
                    location,
                    field.Name,
                    fixSuggestion));
                return;
            }
        }
    }

    static bool CanBeConst(ITypeSymbol type)
    {
        return type.TypeKind == TypeKind.Enum
            || type.SpecialType is
                SpecialType.System_Boolean
                or SpecialType.System_Byte
                or SpecialType.System_Char
                or SpecialType.System_Decimal
                or SpecialType.System_Double
                or SpecialType.System_Int16
                or SpecialType.System_Int32
                or SpecialType.System_Int64
                or SpecialType.System_SByte
                or SpecialType.System_Single
                or SpecialType.System_String
                or SpecialType.System_UInt16
                or SpecialType.System_UInt32
                or SpecialType.System_UInt64;
    }
}
