namespace Mel.DotnetWebService.Tests.FearlessProgramming.CrossContextConcerns.TestDataGeneration.Randomization.Generator;

public record RandomizedExampleValueGenerationResult<T>(T Value, Queue<int> GenerativeSalts);
