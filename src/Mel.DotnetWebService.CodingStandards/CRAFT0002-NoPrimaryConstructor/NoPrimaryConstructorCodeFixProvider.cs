using Microsoft.CodeAnalysis.Editing;
using Microsoft.CodeAnalysis.Formatting;

namespace Mel.DotnetWebService.CodingStandards.CRAFT0002.NoPrimaryConstructor;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(NoPrimaryConstructorCodeFixProvider))]
[Shared]
public sealed class NoPrimaryConstructorCodeFixProvider : CodeFixProvider
{
	public override ImmutableArray<string> FixableDiagnosticIds => [NoPrimaryConstructorAnalyzer.DiagnosticId];

	public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

	public override async Task RegisterCodeFixesAsync(CodeFixContext context)
	{
		var root = await context.Document
			.GetSyntaxRootAsync(context.CancellationToken)
			.ConfigureAwait(false);

		if (root is null)
		{
			return;
		}

		var diagnostic = context.Diagnostics.First();
		var node = root.FindNode(diagnostic.Location.SourceSpan);
		var declaration = node.FirstAncestorOrSelf<TypeDeclarationSyntax>();
		if (declaration is not ClassDeclarationSyntax && declaration is not StructDeclarationSyntax)
		{
			return;
		}
		if (declaration.ParameterList is null)
		{
			return;
		}

		context.RegisterCodeFix(
			CodeAction.Create(
				"Convert to regular constructor",
				ct => ConvertToRegularConstructorAsync(context.Document, declaration, ct),
				"ConvertToRegularConstructor"),
			diagnostic);
	}



	static async Task<Document> ConvertToRegularConstructorAsync(Document document, TypeDeclarationSyntax declaration, CancellationToken cancellationToken)
	{
		var editor = await DocumentEditor
			.CreateAsync(document, cancellationToken)
			.ConfigureAwait(false);

		var semanticModel = await document
			.GetSemanticModelAsync(cancellationToken)
			.ConfigureAwait(false);

		if (semanticModel is null || declaration.ParameterList is null)
		{
			return document;
		}

		var parameters = declaration.ParameterList.Parameters;
		var fields = new List<FieldDeclarationSyntax>();
		var assignments = new List<StatementSyntax>();

		var existingNames = new HashSet<string>(
			declaration.Members.SelectMany(member => member switch
			{
				FieldDeclarationSyntax field => field.Declaration.Variables.Select(variable => variable.Identifier.ValueText),
				PropertyDeclarationSyntax property => [property.Identifier.ValueText],
				EventDeclarationSyntax @event => [@event.Identifier.ValueText],
				MethodDeclarationSyntax method => [method.Identifier.ValueText],
				_ => []
			}),
			StringComparer.Ordinal);

		var replacements = new Dictionary<ISymbol, ExpressionSyntax>(SymbolEqualityComparer.Default);

		for (var i = 0; i < parameters.Count; i++)
		{
			var parameter = parameters[i];

			var parameterSymbol = semanticModel.GetDeclaredSymbol(parameter, cancellationToken);
			if (parameterSymbol is null)
			{
				continue;
			}

			var baseName = $"_{parameter.Identifier.ValueText}";
			var fieldName = baseName;
			var suffix = 1;

			while (!existingNames.Add(fieldName))
			{
				fieldName = baseName + suffix++;
			}

			var fieldIdentifier = SyntaxFactory.Identifier(fieldName);

			var field = SyntaxFactory.FieldDeclaration(
				SyntaxFactory.VariableDeclaration(parameter.Type ?? SyntaxFactory.ParseTypeName(parameterSymbol.Type.ToDisplayString()),
				SyntaxFactory.SingletonSeparatedList(SyntaxFactory.VariableDeclarator(fieldIdentifier))))
				.WithAdditionalAnnotations(Formatter.Annotation)
				.WithoutTrailingTrivia()
				.WithModifiers(SyntaxFactory.TokenList(SyntaxFactory.Token(SyntaxKind.ReadOnlyKeyword)));

			fields.Add(field);

			assignments.Add(
				SyntaxFactory.ExpressionStatement(
					SyntaxFactory.AssignmentExpression(
						SyntaxKind.SimpleAssignmentExpression,
						SyntaxFactory.IdentifierName(fieldIdentifier),
						SyntaxFactory.IdentifierName(parameter.Identifier)))
				.WithAdditionalAnnotations(Formatter.Annotation));

			replacements.Add(
				parameterSymbol,
				SyntaxFactory.MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression, SyntaxFactory.ThisExpression(), SyntaxFactory.IdentifierName(fieldIdentifier)));
		}

		var references = declaration.DescendantNodes()
			.OfType<IdentifierNameSyntax>()
			.Where(identifier =>
			{
				var symbol = semanticModel.GetSymbolInfo(identifier, cancellationToken).Symbol;
				return symbol is IParameterSymbol && replacements.ContainsKey(symbol);
			})
			.ToList();

		var updatedDeclaration = declaration;

		foreach (var reference in references)
		{
			var symbol = semanticModel.GetSymbolInfo(reference, cancellationToken).Symbol;

			if (symbol is not null && replacements.TryGetValue(symbol, out var replacement))
			{
				updatedDeclaration = updatedDeclaration.ReplaceNode(reference, replacement.WithTriviaFrom(reference));
			}
		}

		ConstructorInitializerSyntax? initializer = null;
		var updatedBaseList = updatedDeclaration.BaseList;

		if (updatedBaseList is not null)
		{
			var primaryBaseType = updatedBaseList.Types
				.OfType<PrimaryConstructorBaseTypeSyntax>()
				.FirstOrDefault();

			if (primaryBaseType is not null)
			{
				initializer = SyntaxFactory.ConstructorInitializer(SyntaxKind.BaseConstructorInitializer, primaryBaseType.ArgumentList);

				updatedBaseList = updatedBaseList.ReplaceNode(
					primaryBaseType,
					SyntaxFactory.SimpleBaseType(primaryBaseType.Type).WithTriviaFrom(primaryBaseType));
			}
		}

		var typeSymbol = semanticModel.GetDeclaredSymbol(declaration, cancellationToken);

		var constructor = SyntaxFactory.ConstructorDeclaration(declaration.Identifier)
			.WithParameterList(declaration.ParameterList)
			.WithInitializer(initializer)
			.WithBody(SyntaxFactory.Block(assignments))
			.WithAdditionalAnnotations(Formatter.Annotation);

		updatedDeclaration = updatedDeclaration
			.WithParameterList(null)
			.WithBaseList(updatedBaseList)
			.AddMembers(fields.ToArray())
			.AddMembers(constructor.WithLeadingTrivia(SyntaxFactory.EndOfLine("")))
			.WithAdditionalAnnotations(Formatter.Annotation);

		editor.ReplaceNode(declaration, updatedDeclaration);

		return editor.GetChangedDocument();
	}
}

