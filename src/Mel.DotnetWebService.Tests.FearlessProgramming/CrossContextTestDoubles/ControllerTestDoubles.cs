using Asp.Versioning;
using Mel.DotnetWebService.Api.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using static Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextTestData.Archetypes.ClassArchetype;

namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextTestDoubles;

static class ControllerTestDoubles
{

	[ApiVersion("3")]
	[ApiVersion("2", Deprecated = true)]
	[ApiVersion("1", Deprecated = true)]
	public class StubbedEndpointsSpecificallyCreatedForTests : ApiController
	{
		readonly ILogger<StubbedEndpointsSpecificallyCreatedForTests> _logger;
		public StubbedEndpointsSpecificallyCreatedForTests(ILogger<StubbedEndpointsSpecificallyCreatedForTests> logger)
		{
			_logger = logger;
		}

		public record RequestWithSomeEnumProperty(EnumArchetype.SomeEnum SomeEnum);
		public record ResponseWithSomeEnumProperty(EnumArchetype.SomeEnum SomeEnum, string helloCity);
		string HelloCity(EnumArchetype.SomeEnum someEnum) => DefinedOnlyInApiV1().Replace("world", someEnum.ToString());

		[MapToApiVersion("1")]
		[HttpGet, Route("{someEnum}")]
		public ResponseWithSomeEnumProperty WithEnumInOutputFieldAndInRoute(EnumArchetype.SomeEnum someEnum)
		=> someEnum switch
		{
			EnumArchetype.SomeEnum.TechnicalDefaultEnumValue => throw TestDataIntegrityException.GeneratedBy(GetType(), nameof(WithEnumInOutputFieldAndInRoute), $"Route parameter {nameof(EnumArchetype.SomeEnum)} is {EnumArchetype.SomeEnum.TechnicalDefaultEnumValue}"),
			_ => new(someEnum, HelloCity(someEnum))
		};

		[MapToApiVersion("1")]
		[HttpGet]
		public ResponseWithSomeEnumProperty WithEnumInOutputFieldAndInQueryString([FromQuery]EnumArchetype.SomeEnum someEnum)
		=> someEnum switch
		{
			EnumArchetype.SomeEnum.TechnicalDefaultEnumValue => throw TestDataIntegrityException.GeneratedBy(GetType(), nameof(WithEnumInOutputFieldAndInQueryString), $"Query string {nameof(EnumArchetype.SomeEnum)} is {EnumArchetype.SomeEnum.TechnicalDefaultEnumValue}"),
			_ => new(someEnum, HelloCity(someEnum))
		};

		[MapToApiVersion("1")]
		[HttpPost]
		public ResponseWithSomeEnumProperty WithEnumInOutputFieldAndInRequestBody(RequestWithSomeEnumProperty payload)
		=> payload switch
		{
			{ SomeEnum: EnumArchetype.SomeEnum.TechnicalDefaultEnumValue } => throw TestDataIntegrityException.GeneratedBy(GetType(), nameof(WithEnumInOutputFieldAndInRequestBody), $"Payload contains {nameof(EnumArchetype.SomeEnum)} {EnumArchetype.SomeEnum.TechnicalDefaultEnumValue}"),
			_ => new(payload.SomeEnum, HelloCity(payload.SomeEnum))
		};

		[MapToApiVersion("3")]
		[HttpGet]
		public JsonResult GetHttpProblemTypeFromAnotherController() => new JsonResult(HttpProblemTypeProvider.GetDeveloperMistake());

		[HttpGet]
		public IActionResult CallSomeService([FromServices] InterfaceArchetype.ISomeService someService)
		{
			var input = new InterfaceArchetype.ISomeService.Input();
			var output = someService.Process(input);
			return Ok(output);
		}

		[HttpGet]
		public int DivisionByZero()
		{
			int zero = 0;
			return 1/zero;
		}

		[HttpGet]
		public string DefinedInAllApiVersions() => "Hello, word!";

		[MapToApiVersion("2")]
		[HttpGet]
		public string DefinedOnlyInApiV2() => "Hello world!";

		[MapToApiVersion("2")]
		[MapToApiVersion("1")]
		[HttpGet]
		public string DefinedOnlyInApiV1AndApiV2() => "Hello world";

		[MapToApiVersion("1")]
		[HttpGet]
		public string DefinedOnlyInApiV1() => "hello world";

		public record RequestContainingGuidProperty(Guid Guid);

		[HttpPost]
		public Guid GuidPassThrough(RequestContainingGuidProperty request) => request.Guid;

		[HttpGet]
		public Guid GuidPassThrough(Guid guid) => guid;

		[HttpGet]
		public Guid NonEmptyGuidPassThrough(NonEmptyGuid nonEmptyGuid) => nonEmptyGuid;
		[HttpGet]
		public StrictlyPositiveInt StrictlyPositiveIntPassThrough(StrictlyPositiveInt strictlyPostiveInt) => strictlyPostiveInt;

		[HttpPost]
		public Guid PostGuidInsideBody([FromBody] Guid guid) => guid;
		[HttpPost]
		public Guid[] PostGuidsInsideBody([FromBody] Guid[] guids) => guids;
		[HttpPost]
		public NonEmptyGuid PostNonEmptyGuidInsideBody([FromBody] NonEmptyGuid nonEmptyGuid) => nonEmptyGuid;
		[HttpPost]
		public NonEmptyGuid PostNonEmptyGuidInsideQuery([FromQuery] NonEmptyGuid nonEmptyGuid) => nonEmptyGuid;
		[HttpPost]
		public NonEmptyGuid PostNonEmptyGuidInsideRoute([FromRoute] NonEmptyGuid nonEmptyGuid) => nonEmptyGuid;
		[HttpPost]
		public NonEmptyGuid[] PostArrayOfNonEmptyGuidsInsideBody([FromBody] NonEmptyGuid[] arrayOfNonEmptyGuids) => arrayOfNonEmptyGuids;
		[HttpPost]
		public List<NonEmptyGuid> PostListOfNonEmptyGuidsInsideBody([FromBody] List<NonEmptyGuid> listOfNonEmptyGuids) => listOfNonEmptyGuids;
		[HttpPost]
		public HashSet<NonEmptyGuid> PostHashsetOfNonEmptyGuidsInsideBody([FromBody] HashSet<NonEmptyGuid> hashSetOfNonEmptyGuids) => hashSetOfNonEmptyGuids;
		[HttpPost]
		public EncapsulationOfAnArrayOfNonEmptyGuidsExposingAFactoryMethodTakingAnIEnumerableParameter PostEncapsulationOfAnArrayOfNonEmptyGuidsExposingAFactoryMethodTakingAnIenumerableParameterInsideBody([FromBody] EncapsulationOfAnArrayOfNonEmptyGuidsExposingAFactoryMethodTakingAnIEnumerableParameter encapsulationOfAnArrayOfNonEmptyGuidsExposingAFactoryMethodTakingAnIenumerableParameter) => encapsulationOfAnArrayOfNonEmptyGuidsExposingAFactoryMethodTakingAnIenumerableParameter;
		[HttpPost]
		public EncapsulationOfAHashSetOfNonEmptyGuidsExposingAFactoryMethodTakingAnIEnumerableParameter PostEncapsulationOfAHashsetOfNonEmptyGuidsExposingAFactoryMethodTakingAnIenumerableParameterInsideBody([FromBody] EncapsulationOfAHashSetOfNonEmptyGuidsExposingAFactoryMethodTakingAnIEnumerableParameter encapsulationOfAHashSetOfNonEmptyGuidsExposingAFactoryMethodTakingAnIEnumerableParameter) => encapsulationOfAHashSetOfNonEmptyGuidsExposingAFactoryMethodTakingAnIEnumerableParameter;
		[HttpPost]
		public EncapsulationOfAHashSetOfNonEmptyGuidsExposingAFactoryMethodTakingAnIEnumerableOfGuidsParameter PostEncapsulationOfAHashsetOfNonEmptyGuidsExposingAFactoryMethodTakingAnIenumerableOfGuidsParameterInsideBody([FromBody] EncapsulationOfAHashSetOfNonEmptyGuidsExposingAFactoryMethodTakingAnIEnumerableOfGuidsParameter encapsulationOfAHashSetOfNonEmptyGuidsExposingAFactoryMethodTakingAnIEnumerableOfGuidsParameter) => encapsulationOfAHashSetOfNonEmptyGuidsExposingAFactoryMethodTakingAnIEnumerableOfGuidsParameter;
		[HttpPost]
		public IEnumerable<NonEmptyGuid> PostIenumerableOfNonEmptyGuidsInsideBody([FromBody] IEnumerable<NonEmptyGuid> ienumerableOfNonEmptyGuids) => ienumerableOfNonEmptyGuids;
		[HttpPost]
		public Dictionary<string, NonEmptyGuid> PostDictionaryWithStringKeysAndNonEmptyGuidValuesInsideBody([FromBody] Dictionary<string, NonEmptyGuid> dictionaryWithStringKeysAndNonEmptyGuidValues) => dictionaryWithStringKeysAndNonEmptyGuidValues;
		[HttpPost]
		public NonEmptyGuid[][] PostArrayOfArraysOfNonEmptyGuidsInsideBody([FromBody] NonEmptyGuid[][] arrayOfArraysOfNonEmptyGuids) => arrayOfArraysOfNonEmptyGuids;
		[HttpGet]
		public NonEmptyGuid GetNonEmptyGuidInsideQuery([FromQuery] NonEmptyGuid nonEmptyGuid) => nonEmptyGuid;

		[HttpGet("{nonEmptyGuid}")]
		public NonEmptyGuid GetNonEmptyGuidInsideRoute([FromRoute] NonEmptyGuid nonEmptyGuid) => nonEmptyGuid;

		[HttpPost]
		public PositionalRecordContainingANonEmptyGuid PostPositionalRecordContainingNonEmptyGuidInsideBody([FromBody] PositionalRecordContainingANonEmptyGuid recordContainingNonEmptyGuid) => recordContainingNonEmptyGuid;
		[HttpPost]
		public PositionalRecordContainingANullableNonEmptyGuid PostPositionalRecordContainingNullableNonEmptyGuidInsideBody([FromBody] PositionalRecordContainingANullableNonEmptyGuid recordContainingNonEmptyGuid) => recordContainingNonEmptyGuid;
		[HttpPost]
		public GetSetStyleClassContainingANonEmptyGuid PostGetSetStyleClassContainingNonEmptyGuidInsideBody([FromBody] GetSetStyleClassContainingANonEmptyGuid getSetStyleClassContainingNonEmptyGuid) => getSetStyleClassContainingNonEmptyGuid;
		[HttpPost]
		public PositionalRecordContainingAPositionalRecordContainingANonEmptyGuid PostPositionalRecordContainingPositionalRecordContainingNonEmptyGuidInsideBody([FromBody] PositionalRecordContainingAPositionalRecordContainingANonEmptyGuid recordContainingRecordContainingNonEmptyGuid) => recordContainingRecordContainingNonEmptyGuid;
		[HttpPost]
		public PositionalRecordContainingAPositionalRecordContainingANonEmptyGuid[] PostArrayOfPositionalRecordsContainingPositionalRecordContainingNonEmptyGuidInsideBody([FromBody] PositionalRecordContainingAPositionalRecordContainingANonEmptyGuid[] arrayOfRecordsContainingRecordContainingNonEmptyGuid) => arrayOfRecordsContainingRecordContainingNonEmptyGuid;
		[HttpPost]
		public List<PositionalRecordContainingAPositionalRecordContainingANonEmptyGuid> PostListOfPositionalRecordsContainingPositionalRecordContainingNonEmptyGuidInsideBody([FromBody] List<PositionalRecordContainingAPositionalRecordContainingANonEmptyGuid> listOfRecordsContainingRecordContainingNonEmptyGuid) => listOfRecordsContainingRecordContainingNonEmptyGuid;
		[HttpPost]
		public IEnumerable<PositionalRecordContainingAPositionalRecordContainingANonEmptyGuid> PostIenumerableOfPositionalRecordsContainingPositionalRecordContainingNonEmptyGuidInsideBody([FromBody] IEnumerable<PositionalRecordContainingAPositionalRecordContainingANonEmptyGuid> ienumerableOfRecordsContainingRecordContainingNonEmptyGuid) => ienumerableOfRecordsContainingRecordContainingNonEmptyGuid;
		[HttpPost]
		public PositionalRecordContainingAPositionalRecordContainingAnArrayOfNonEmptyGuids PostPositionalRecordContainingPositionalRecordContainingAnArrayOfNonEmptyGuidsInsideBody([FromBody] PositionalRecordContainingAPositionalRecordContainingAnArrayOfNonEmptyGuids recordContainingRecordContainingAnArrayOfNonEmptyGuids) => recordContainingRecordContainingAnArrayOfNonEmptyGuids;
		[HttpPost]
		public PositionalRecordContainingAPositionalRecordContainingAListOfNonEmptyGuids PostPositionalRecordContainingPositionalRecordContainingAListOfNonEmptyGuidsInsideBody([FromBody] PositionalRecordContainingAPositionalRecordContainingAListOfNonEmptyGuids recordContainingRecordContainingAListOfNonEmptyGuids) => recordContainingRecordContainingAListOfNonEmptyGuids;
		[HttpPost]
		public PositionalRecordContainingAnArrayOfNonEmptyGuids PostPositionalRecordContainingAnArrayOfNonEmptyGuidsInsideBody([FromBody] PositionalRecordContainingAnArrayOfNonEmptyGuids recordContainingAnArrayOfNonEmptyGuids) => recordContainingAnArrayOfNonEmptyGuids;
		[HttpPost]
		public PositionalRecordContainingAnArrayOfNonEmptyGuidsAndAnArrayOfInts PostPositionalRecordContainingAnArrayOfNonEmptyGuidsAndAnArrayOfIntsInsideBody([FromBody] PositionalRecordContainingAnArrayOfNonEmptyGuidsAndAnArrayOfInts recordContainingAnArrayOfNonEmptyGuidsAndAnArrayOfInts) => recordContainingAnArrayOfNonEmptyGuidsAndAnArrayOfInts;
		[HttpPost]
		public PositionalRecordContainingAListOfNonEmptyGuids PostPositionalRecordContainingAListOfNonEmptyGuidsInsideBody([FromBody] PositionalRecordContainingAListOfNonEmptyGuids recordContainingAListOfNonEmptyGuids) => recordContainingAListOfNonEmptyGuids;
		[HttpPost]
		public PositionalRecordContainingAnIEnumerableOfNonEmptyGuids PostPositionalRecordContainingAnIenumerableOfNonEmptyGuidsInsideBody([FromBody] PositionalRecordContainingAnIEnumerableOfNonEmptyGuids recordContainingAnIEnumerableOfNonEmptyGuids) => recordContainingAnIEnumerableOfNonEmptyGuids;
		[HttpPost]
		public IEnumerable<PositionalRecordContainingANonEmptyGuid> PostIenumerableOfPositionalRecordsContainingANonEmptyGuidInsideBody([FromBody] IEnumerable<PositionalRecordContainingANonEmptyGuid> ienumerableOfRecordsNonEmptyGuid) => ienumerableOfRecordsNonEmptyGuid;

		[HttpPost]
		public PositionalRecordContainingANonEmptyGuid[] PostArrayOfPositionalRecordsContainingNonEmptyGuidInsideBody([FromBody] PositionalRecordContainingANonEmptyGuid[] recordsContainingNonEmptyGuid) => recordsContainingNonEmptyGuid;
		[HttpPost]
		public PositionalRecordContainingANonEmptyGuid[] PostArrayOfPositionalRecordsContainingANonEmptyGuidInsideBody([FromBody] PositionalRecordContainingANonEmptyGuid[] recordsContainingNonEmptyGuid) => recordsContainingNonEmptyGuid;
		[HttpPost]
		public List<PositionalRecordContainingANonEmptyGuid> PostListOfPositionalRecordsContainingANonEmptyGuidInsideBody([FromBody] List<PositionalRecordContainingANonEmptyGuid> recordsContainingNonEmptyGuid) => recordsContainingNonEmptyGuid;

		[HttpPost]
		public PositionalRecordContainingAGuid[] PostPositionalRecordsContainingGuidInsideBody([FromBody] PositionalRecordContainingAGuid[] recordsContainingGuid) => recordsContainingGuid;

		[HttpPost]
		public NonEmptyHashSet<Guid> PostNonEmptyHashsetOfGuidsInsideBody([FromBody] NonEmptyHashSet<Guid> nonEmptyHashSetOfGuids) => nonEmptyHashSetOfGuids;
	}
}
