using System.Collections.Immutable;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CleanCodeWay;
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class MethodLinesAnalyzer : DiagnosticAnalyzer
{
    private const string DiagnosticId = "CC0002";

    private static readonly LocalizableString Title = new LocalizableResourceString(nameof(Resources.CC0002Title),
        Resources.ResourceManager, typeof(Resources));

    private static readonly LocalizableString MessageFormat =
        new LocalizableResourceString(nameof(Resources.CC0002MessageFormat), Resources.ResourceManager,
            typeof(Resources));

    private static readonly LocalizableString Description =
        new LocalizableResourceString(nameof(Resources.CC0002Description), Resources.ResourceManager,
            typeof(Resources));

    private const string Category = "Usage";


    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterSyntaxNodeAction(AnalyzeSyntax, SyntaxKind.MethodDeclaration);
    }

    private void AnalyzeSyntax(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not MethodDeclarationSyntax method)
            return;


        var methodLines = method.Body?.GetText(Encoding.UTF8).Lines;
        if (methodLines?.Count <= 20)
            return;
        
        var diagnostic = Diagnostic.Create(Rule,
            method.GetLocation(),
            method.Identifier.ValueText);

        context.ReportDiagnostic(diagnostic);
    }

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    private static readonly DiagnosticDescriptor Rule = new(DiagnosticId, Title, MessageFormat, Category,
        DiagnosticSeverity.Error, isEnabledByDefault: true, description: Description);
}