namespace Mel.DotnetWebService.Api.CrossContextConcerns.DataValidity.ConstrainedTypes.ApiDescription;

public partial class ConstrainedTypeComponentNameProvider
{
	readonly HashSet<string> ComponentNamesProvided = [];

	public bool HasProvided(string componentNameCandidate)
	=> ComponentNamesProvided.Contains(componentNameCandidate);

	public string GetUniqueComponentName(Type constrainedType)
	{
		var uniqueComponentName = constrainedType.FullName!;
		ComponentNamesProvided.Add(uniqueComponentName);

		return uniqueComponentName;
	}
}
