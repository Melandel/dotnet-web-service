namespace Mel.DotnetWebService.CodingStandards.CRAFT0002.NoPrimaryConstructor;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NoPrimaryConstructorAnalyzer : DiagnosticAnalyzer
{
	public const string DiagnosticId = "CRAFT0002";
	public const string RuleInstruction = "Avoid primary constructors";
	public const string RuleDescription = "Primary constructors are allowed only for positional records";
	public const string RuleMotivation = "Primary constructors prevent making fields readonly, which is a valuable constraint.";
	public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
	static readonly DiagnosticDescriptor Rule = new(
		DiagnosticId,
		RuleInstruction,
		RuleDescription,
		RulesCategory.CRAFT,
		DefaultRulesSeverity.Error,
		AreRulesEnabledByDefault.Absolutely,
		RuleMotivation);

	public override void Initialize(AnalysisContext context)
	{
		context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

		context.EnableConcurrentExecution();

		context.RegisterSyntaxNodeAction(AnalyzeClassDeclaration, SyntaxKind.ClassDeclaration);

		context.RegisterSyntaxNodeAction(AnalyzeStructDeclaration, SyntaxKind.StructDeclaration);
	}

	static void AnalyzeClassDeclaration(SyntaxNodeAnalysisContext context)
	{
		var declaration = (ClassDeclarationSyntax)context.Node;
		if (declaration.ParameterList is null)
		{
			return;
		}

		context.ReportDiagnostic(Diagnostic.Create(Rule, declaration.ParameterList.GetLocation()));
	}

	static void AnalyzeStructDeclaration(SyntaxNodeAnalysisContext context)
	{
		var declaration = (StructDeclarationSyntax)context.Node;
		if (declaration.ParameterList is null)
		{
			return;
		}

		context.ReportDiagnostic(Diagnostic.Create(Rule, declaration.ParameterList.GetLocation()));
	}

	static void AnalyzeRecordDeclaration(SyntaxNodeAnalysisContext context)
	{
		var declaration = (RecordDeclarationSyntax)context.Node;
		if (declaration.ParameterList is null)
		{
			return;
		}

		context.ReportDiagnostic(Diagnostic.Create(Rule, declaration.ParameterList.GetLocation()));
	}
}

