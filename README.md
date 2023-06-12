## What is dotnet-web-service?
`dotnet-web-service` is a git repository hosting the implementation of a web service using `ASP.NET`.

This web service returns a greeting message directed at more-or-less random people.

## What is dotnet-web-service for?
As an aspiring software craftsmanship, I try to raise the bar of professional software development by practicing it and helping others learn the craft.

Through this work I have come to develop an opinionated vision of what the word `clean` represents to _me_ - also, I do understand that my preferences are _personal and subjective to my own system of values_.

This repository serves as a tangible representation of my current position on my software craftsmanship journey.

## What problem(s) does dotnet-web-service solve?
### 1) Reusing keystrokes
* Software developers across all teams have different systems of value and different levels of knowledge.
* As I come across more and more in my career, I often end up making the same decisions and having to explain them over and over again.
* **Writing down decisions and providing explanations on a public document may sometimes help me reuse some common arguments.**

### 2) Providing a proof-of-concept
* There are a lot, and I mean _a lot_, of aspects to a clean software.
* To name a few: `versioning policy`, `error handling policy`, `testing strategy`, `logging policy`, `living documentation`, `performances`, `expressiveness`, `ability to evolve easily`.
* **With so many aspects entangled in the final implementation, having a proof-of-concept close at hand becomes handy for maturing & sharing ideas.**

### 3) Bootstrapping consistent projects with consistent nice-to-have policies
* `nice-to-have policies` are aspects of clean software that are _highly_ valuable yet _not_ prioritized at the beginning of most projects: `versioning`, `documentation`, `error handling`, etc.
* In my experience, `Consistency` never matters in the present moment, but after months or years, it becomes a requirement because of source code accumulation.
* **A base implementation with `nice-to-have policies` and `consistency` aspects already covered in _some_ way, prevents them from being neglected entirely in the future.**

## How does dotnet-web-service accomplish its goals?
It does it through
1. 🔨 granular git `commits`
1. 📝 markdown documentation in the `adl/` folder
1. 🗺️ the following `folder structure`

<!-- BEGIN UpdateAutoFileStructureInsideRootReadme -->
```text
📁
├── 📁 adl    → Decisions that every contribution must [have] conform[ed] to [at some point in time]
│               · filesystem structure, technology choices, …
│
├── 📁 cicd   → Configuration items for pipelines triggered when code changes
│               · integrating contributions in the source code, releases, …
│
├── 📁 res    → Static resources
│               · images, documents, …
│
└── 📁 src    → Source code
    │           · production code, automated tests, …
    │
    └── 📁 Mel.DotnetWebService.Tests.FearlessProgramming   → Fast, automated tests [multiple executions per minute], useful during source code writing
        │                                                     · PingShould.Return_200_OK(), EnumTypesShould.DeclareATechnicalDefaultEnumValue(), …
        │
        ├── 📁 TestData      → Mutualized, reusable & named pieces of data
        │   │                  · StringTestCases.EdgeCases, ArrayArchetypes.ContainingDuplicates, …
        │   │
        │   ├── 📁 Archetypes   → Emblematic, reusable, unitary data values
        │   │                     · StringArchetype.Foo, IntegerArchetype.NegativeNumber, …
        │   │
        │   └── 📁 TestCases    → Named listings of test data
        │                         · StringTestCases.EdgeCases, CollectionTestCases.EdgeCases, …
        │
        ├── 📁 TestDoubles   → Simulated objects with configurable behavior/implementation
        │                      · ServiceTestDouble.Dummy, ServiceTestDouble.StubThatThrows, …
        │
        └── 📁 TestSuites    → Tests
                               · PingShould.Return_200_OK(), EnumTypesShould.DeclareATechnicalDefaultEnumValue(), …
```
<!-- END UpdateAutoFileStructureInsideRootReadme -->

## How do I use dotnet-web-service?
By looking at the commits in chronological order.
