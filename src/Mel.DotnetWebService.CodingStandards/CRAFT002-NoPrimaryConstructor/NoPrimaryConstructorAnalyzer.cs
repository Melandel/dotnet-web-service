namespace Mel.DotnetWebService.CodingStandards.CRAFT002.NoPrimaryConstructor;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NoPrimaryConstructorAnalyzer : DiagnosticAnalyzer
{
	public const string DiagnosticId = "CRAFT002";

	static readonly DiagnosticDescriptor Rule = new(
		id: DiagnosticId,
		title: "Avoid primary constructors",
		messageFormat: "Primary constructors are not allowed except for positional records",
		category: "Usage",
		defaultSeverity: DiagnosticSeverity.Warning,
		isEnabledByDefault: true,
		description: "Readonly constraint should be applicable to fields, which Primary constructors actively prevent.");

	public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics
	=> [Rule];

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

