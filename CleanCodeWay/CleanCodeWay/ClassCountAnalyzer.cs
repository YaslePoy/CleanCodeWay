using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CleanCodeWay;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class ClassCountAnalyzer : DiagnosticAnalyzer
{
    private const string DiagnosticId = "CC0001";

    private static readonly LocalizableString Title = new LocalizableResourceString(nameof(Resources.CC0001Title),
        Resources.ResourceManager, typeof(Resources));

    private static readonly LocalizableString MessageFormat =
        new LocalizableResourceString(nameof(Resources.CC0001MessageFormat), Resources.ResourceManager,
            typeof(Resources));

    private static readonly LocalizableString Description =
        new LocalizableResourceString(nameof(Resources.CC0001Description), Resources.ResourceManager,
            typeof(Resources));

    private const string Category = "Usage";


    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterSyntaxNodeAction(AnalyzeSyntax, SyntaxKind.ClassDeclaration);
    }

    private void AnalyzeSyntax(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not ClassDeclarationSyntax classDeclarationNode)
            return;

        if (classDeclarationNode.Parent is ClassDeclarationSyntax)
            return;


        var filespace = classDeclarationNode.Parent as BaseNamespaceDeclarationSyntax;
        var members = filespace.Members;

        if (members.ToImmutableArray().Count(i => i is ClassDeclarationSyntax) <= 1)
            return;
        
        var diagnostic = Diagnostic.Create(Rule,
            classDeclarationNode.GetLocation(),
            classDeclarationNode.Identifier.ValueText);
        
        context.ReportDiagnostic(diagnostic);
        
    }

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    private static readonly DiagnosticDescriptor Rule = new(DiagnosticId, Title, MessageFormat, Category,
        DiagnosticSeverity.Error, isEnabledByDefault: true, description: Description);
}