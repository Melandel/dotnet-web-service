namespace Mel.DotnetWebService.CodingStandards.CRAFT0001.NoPrivateModifier;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NoPrivateModifierAnalyzer : DiagnosticAnalyzer
{
	public const string DiagnosticId = "CRAFT0001";
	public const string RuleInstruction = "Avoid private modifier";
	public const string RuleDescription = "The 'private' modifier is not allowed on class members";
	public const string RuleMotivation = "We want to incentivize responsibility by making the use of `public` a decision as visible, and intentional, as possible.";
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

		context.RegisterSyntaxNodeAction(AnalyzeMember, SyntaxKind.ClassDeclaration);
	}

	static void AnalyzeMember(SyntaxNodeAnalysisContext context)
	{
		var classDeclaration = (ClassDeclarationSyntax)context.Node;

		foreach (var member in classDeclaration.Members)
		{
			SyntaxToken privateToken = default;

			switch (member)
			{
				case FieldDeclarationSyntax field:
					privateToken = FindPrivate(field.Modifiers);
					break;
				case MethodDeclarationSyntax method:
					if (!HasGeneratedRegexAttribute(method, context.SemanticModel))
					{
						privateToken = FindPrivate(method.Modifiers);
					}
					break;
				case PropertyDeclarationSyntax property:
					privateToken = FindPrivate(property.Modifiers);
					break;
				case EventDeclarationSyntax eventDeclaration:
					privateToken = FindPrivate(eventDeclaration.Modifiers);
					break;
				case EventFieldDeclarationSyntax eventField:
					privateToken = FindPrivate(eventField.Modifiers);
					break;
				case ConstructorDeclarationSyntax constructor:
					privateToken = FindPrivate(constructor.Modifiers);
					break;
				case DestructorDeclarationSyntax destructor:
					privateToken = FindPrivate(destructor.Modifiers);
					break;
				case IndexerDeclarationSyntax indexer:
					privateToken = FindPrivate(indexer.Modifiers);
					break;
				case OperatorDeclarationSyntax op:
					privateToken = FindPrivate(op.Modifiers);
					break;
				case ConversionOperatorDeclarationSyntax conversion:
					privateToken = FindPrivate(conversion.Modifiers);
					break;
			}

			if (privateToken != default)
			{
				context.ReportDiagnostic(Diagnostic.Create(Rule, privateToken.GetLocation()));
			}
		}
	}

	static SyntaxToken FindPrivate(SyntaxTokenList modifiers)
	{
		foreach (var modifier in modifiers)
		{
			if (modifier.IsKind(SyntaxKind.PrivateKeyword))
			{
				return modifier;
			}
		}

		return default;
	}

	static bool HasGeneratedRegexAttribute(MethodDeclarationSyntax method, SemanticModel semanticModel)
	{
		var symbol = semanticModel.GetDeclaredSymbol(method);
		var symbolHasGeneratedRegexAttribute = symbol
			?.GetAttributes()
			.Any(attr => attr.AttributeClass?.ToDisplayString() == "System.Text.RegularExpressions.GeneratedRegexAttribute");

		return symbolHasGeneratedRegexAttribute == true;
	}
}
