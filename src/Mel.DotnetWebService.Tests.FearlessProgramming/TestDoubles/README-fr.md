# [Test Doubles][testdoubles]
Objets simulés avec comportement/une implémentation configurables : ServiceTestDouble.Dummy, ServiceTestDouble.StubThatThrows, …

Autres exemples :
* `RandomNumberProviderTestDouble.Stub with { Return = 42 }`
* `ObjectRepositoryTestDouble.Fake with { Implementation = new Dictionary<Guid, object>() }`
* `ServiceTestDouble.Spy with { UseReport = new Dictionary<MethodInfo, SpyReport<IService>>() }`
* `ServiceTestDouble.Mock with { Behavior = "Do nothing half of the time" }`
* `ServiceTestDouble.Configure with { Method1ShouldAlwaysReturn = "foo", Method2Behavior = "Do nothing half of the time" }`

[testdoubles](https://blog.cleancoder.com/uncle-bob/2014/05/14/TheLittleMocker.html)
