using System.Reflection;
using Mel.DotnetWebService.CrossCuttingConcerns.DataValidity.ConstrainedTypes.Runtime;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.ConstrainedTypes;

static partial class Integration
{
	public static class TypesLoading
	{
		static readonly Assembly ExecutingAssembly = Assembly.GetExecutingAssembly();

		public static void LoadConstrainedTypesFromExecutingAssemblyIfNecessary()
		=> ConstrainedTypeInfos.LoadConstrainedTypesDeclaredIn(ExecutingAssembly);
	}
}
