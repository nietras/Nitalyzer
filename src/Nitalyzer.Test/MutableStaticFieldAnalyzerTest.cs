using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Nitalyzer.Test;

[TestClass]
public sealed class MutableStaticFieldAnalyzerTest
{
    [TestMethod]
    public async Task ReportsMutableStaticField()
    {
        const string source = """
            class Sample
            {
                static int s_foo;
            }
            """;

        var diagnostics = await AnalyzeAsync(source).ConfigureAwait(false);

        Assert.AreEqual(1, diagnostics.Length);
        Assert.AreEqual(DiagnosticIds.MutableStaticField, diagnostics[0].Id);
        Assert.AreEqual("Nitalyzer", diagnostics[0].Descriptor.Category);
        Assert.AreEqual(DiagnosticSeverity.Warning, diagnostics[0].Severity);
    }

    [TestMethod]
    public async Task IgnoresImmutableAndInstanceFields()
    {
        const string source = """
            class Sample
            {
                const int Constant = 1;
                static readonly int s_readonly = 1;
                int m_instance;
                int Property { get; set; }

                void Method()
                {
                    int local = 0;
                }
            }
            """;

        var diagnostics = await AnalyzeAsync(source).ConfigureAwait(false);

        Assert.AreEqual(0, diagnostics.Length);
    }

    [TestMethod]
    public async Task CanDisableThroughDiagnosticOptions()
    {
        const string source = """
            class Sample
            {
                static int s_foo;
            }
            """;

        var diagnostics = await AnalyzeAsync(source, ReportDiagnostic.Suppress).ConfigureAwait(false);

        Assert.AreEqual(0, diagnostics.Length);
    }

    [TestMethod]
    public async Task CanEscalateThroughDiagnosticOptions()
    {
        const string source = """
            class Sample
            {
                static int s_foo;
            }
            """;

        var diagnostics = await AnalyzeAsync(source, ReportDiagnostic.Error).ConfigureAwait(false);

        Assert.AreEqual(1, diagnostics.Length);
        Assert.AreEqual(DiagnosticSeverity.Error, diagnostics[0].Severity);
    }

    static async Task<ImmutableArray<Diagnostic>> AnalyzeAsync(
        string source,
        ReportDiagnostic? reportDiagnostic = null)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(
            source,
            CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.Preview));
        var compilationOptions = new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary);
        if (reportDiagnostic is not null)
        {
            compilationOptions = compilationOptions.WithSpecificDiagnosticOptions(
                ImmutableDictionary<string, ReportDiagnostic>.Empty.Add(
                    DiagnosticIds.MutableStaticField,
                    reportDiagnostic.Value));
        }

        var compilation = CSharpCompilation.Create(
            "TestAssembly",
            [syntaxTree],
            [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)],
            compilationOptions);
        var analyzers = ImmutableArray.Create<DiagnosticAnalyzer>(
            new MutableStaticFieldAnalyzer());

        return await compilation.WithAnalyzers(analyzers).GetAnalyzerDiagnosticsAsync().ConfigureAwait(false);
    }
}
