## NUnit 5.1.0-beta.1 - December 6, 2026

There are 53 issues fixed in this release.

This is a beta of NUnit 5.1, a feature release. Please try it and report any problems before the final 5.1.0.

Cancellation is the main theme. `CancelAfter` now also works on `SetUp`, `TearDown`, `OneTimeSetUp` and
`OneTimeTearDown` methods. A new global cancellation token, available as `TestContext.CurrentContext.CancellationToken`
or as a `CancellationToken` parameter, is cancelled when a test run is stopped, so tests that observe it stop at once.

NUnit 5.1 supports C# 15 union types in `Is.Null`, `Is.Default`, `Is.InstanceOf`, `Is.TypeOf`, `Is.AssignableTo` and
`Is.AssignableFrom`. Numeric assertions handle `Int128`, `UInt128` and `Half` like the other numeric types, and a series
of fixes makes comparisons between mixed numeric types, and with tolerances, give the right result.

Tests can now be partitioned by fixture, `TestFixtureData` can set categories, descriptions and properties, stack traces
of failures show only your own code, and `RetryAttribute` exposes its try count. Bug fixes include a hang in parallel
runs, `DependsOnFixture` ordering, async tests under NativeAOT and a crash in `CancelAfter`.

### Enhancements

* [5628](https://github.com/nunit/nunit/issues/5628) Add union support to `AssignableTo` and `AssignableFrom`. Thanks to NUnit Team member [Manfred Brands](https://github.com/manfred-brands) for [PR 5599](https://github.com/nunit/nunit/pull/5599)
* [5612](https://github.com/nunit/nunit/issues/5612) Support CancelAfter on SetUp, TearDown, OneTimeSetUp and OneTimeTearDown methods. Thanks to NUnit Team member [Manfred Brands](https://github.com/manfred-brands) for [PR 5613](https://github.com/nunit/nunit/pull/5613)
* [5598](https://github.com/nunit/nunit/issues/5598) Add support for C#15 Unions in Is.Null and Is.Default. Thanks to NUnit Team member [Manfred Brands](https://github.com/manfred-brands) for [PR 5599](https://github.com/nunit/nunit/pull/5599)
* [5597](https://github.com/nunit/nunit/issues/5597) Remove "ROTOR" and "SSCLI" from list of explicitly targetable platforms. Thanks to NUnit Team member [Steven Weerdenburg](https://github.com/stevenaw) for [PR 5603](https://github.com/nunit/nunit/pull/5603)
* [5583](https://github.com/nunit/nunit/issues/5583) Add support for C#15 Unions in Is.InstanceOf and Is.TypeOf. Thanks to NUnit Team member [Steven Weerdenburg](https://github.com/stevenaw) for [PR 5594](https://github.com/nunit/nunit/pull/5594)
* [5565](https://github.com/nunit/nunit/issues/5565) Expose RetryAttribute's try count as a read-only property. Thanks to [Tomek](https://github.com/tomekpaszek) for [PR 5567](https://github.com/nunit/nunit/pull/5567)
* [5452](https://github.com/nunit/nunit/issues/5452) Skip creating a PartitionFilter when passing a partition count of 1. Thanks to [Nurullah Türkoğlu](https://github.com/nurullahturkoglu) for [PR 5455](https://github.com/nunit/nunit/pull/5455)
* [5433](https://github.com/nunit/nunit/issues/5433) Support type coercion of new numerics for failed assertions. Thanks to NUnit Team member [Steven Weerdenburg](https://github.com/stevenaw) for [PR 5446](https://github.com/nunit/nunit/pull/5446)
* [5432](https://github.com/nunit/nunit/issues/5432) Support type coercion of new numerics for greaterthan/lessthan. Thanks to NUnit Team member [Steven Weerdenburg](https://github.com/stevenaw) for [PR 5488](https://github.com/nunit/nunit/pull/5488)
* [5394](https://github.com/nunit/nunit/issues/5394) Update DisplayNames to show min/max value and NaN literals for new numeric types. Thanks to NUnit Team member [Steven Weerdenburg](https://github.com/stevenaw) for [PR 5437](https://github.com/nunit/nunit/pull/5437)
* [5165](https://github.com/nunit/nunit/issues/5165) Partitioning Tests by Fixture. Thanks to NUnit Team member [Steven Weerdenburg](https://github.com/stevenaw) for [PR 5442](https://github.com/nunit/nunit/pull/5442)
* [5043](https://github.com/nunit/nunit/issues/5043) Improve StackTrace filter. Thanks to NUnit Team member [Manfred Brands](https://github.com/manfred-brands) for [PR 5560](https://github.com/nunit/nunit/pull/5560)
* [3862](https://github.com/nunit/nunit/issues/3862) Setting category for each tests from TestFixtureSource. Thanks to [Siddhesh Bhojane](https://github.com/siddheshbhojane13) for [PR 5512](https://github.com/nunit/nunit/pull/5512)
* [3513](https://github.com/nunit/nunit/issues/3513) Support for CancelAfter in OneTimeSetUp and OneTimeTearDown. Thanks to NUnit Team member [Manfred Brands](https://github.com/manfred-brands) for [PR 5610](https://github.com/nunit/nunit/pull/5610)
* [1821](https://github.com/nunit/nunit/issues/1821) Responding to cooperative cancellation within test fixture. Thanks to NUnit Team member [Manfred Brands](https://github.com/manfred-brands) for [PR 5463](https://github.com/nunit/nunit/pull/5463)

### Bug fixes

* [5577](https://github.com/nunit/nunit/issues/5577) `CancelAfter` can crash the test host with `ObjectDisposedException` when the timeout expires as the test ends. Thanks to [Rimaz Saththar](https://github.com/Rimaz17) for [PR 5581](https://github.com/nunit/nunit/pull/5581)
* [5561](https://github.com/nunit/nunit/issues/5561) When SuccessException is thrown by Assert.Pass, the CurrentResult is set to Inconclusive. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 5519](https://github.com/nunit/nunit/pull/5519)
* [5554](https://github.com/nunit/nunit/issues/5554) Async tests are Invalid under NativeAOT. Thanks to [Tomek](https://github.com/tomekpaszek) for [PR 5555](https://github.com/nunit/nunit/pull/5555)
* [5539](https://github.com/nunit/nunit/issues/5539) Numerics.AreEqual compares decimal with double/float/Half differently than Compare. Thanks to NUnit Team member [Manfred Brands](https://github.com/manfred-brands) for [PR 5540](https://github.com/nunit/nunit/pull/5540)
* [5526](https://github.com/nunit/nunit/issues/5526) GreaterThan/LessThan (OrEqualTo) assertions can fail when the tolerance range exceeds type bounds on integral types. Thanks to NUnit Team member [Steven Weerdenburg](https://github.com/stevenaw) for [PR 5488](https://github.com/nunit/nunit/pull/5488)
* [5523](https://github.com/nunit/nunit/issues/5523) A warning in OneTimeTearDown hides a child test failure in the fixture result. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 5527](https://github.com/nunit/nunit/pull/5527)
* [5521](https://github.com/nunit/nunit/issues/5521) `Reflect.InvokeMethod` does not unwrap `TargetInvocationException` when stack traces lack method names. Thanks to [Tomek](https://github.com/tomekpaszek) for [PR 5524](https://github.com/nunit/nunit/pull/5524)
* [5520](https://github.com/nunit/nunit/issues/5520) `Assert.Catch(Action, string, params object[])` fails for derived exceptions. Thanks to [Tomek](https://github.com/tomekpaszek) for [PR 5525](https://github.com/nunit/nunit/pull/5525)
* [5518](https://github.com/nunit/nunit/issues/5518) Assert.Warn does not set TestContext.CurrentContext.Result.Message until the test ends. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 5522](https://github.com/nunit/nunit/pull/5522)
* [5517](https://github.com/nunit/nunit/issues/5517) Assert.Inconclusive with message does not set the TestContext.CurrentResult.Message property. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 5519](https://github.com/nunit/nunit/pull/5519)
* [5507](https://github.com/nunit/nunit/issues/5507) Numeric comparison with Tolerance can give wrong results. Thanks to NUnit Team member [Manfred Brands](https://github.com/manfred-brands) for [PR 5541](https://github.com/nunit/nunit/pull/5541)
* [5494](https://github.com/nunit/nunit/issues/5494) TestSuite.Copy() loses TypeInfo and fixture state, so copied fixtures skip OneTimeSetUp/OneTimeTearDown. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 5495](https://github.com/nunit/nunit/pull/5495)
* [5479](https://github.com/nunit/nunit/issues/5479) DependsOnFixture skips dependent fixture under ParallelWorkItemDispatcher (default). Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 5483](https://github.com/nunit/nunit/pull/5483)
* [5478](https://github.com/nunit/nunit/issues/5478) DependsOnFixture ignored when namespace suite's first child is not a fixture. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 5483](https://github.com/nunit/nunit/pull/5483)
* [5472](https://github.com/nunit/nunit/issues/5472) Mixed signed and unsigned comparison can throw OverflowException. Thanks to NUnit Team member [Manfred Brands](https://github.com/manfred-brands) for [PR 5534](https://github.com/nunit/nunit/pull/5534)
* [5468](https://github.com/nunit/nunit/issues/5468) StopOnError keeps running already dispatched WorkItems. Thanks to NUnit Team member [Manfred Brands](https://github.com/manfred-brands) for [PR 5469](https://github.com/nunit/nunit/pull/5469)
* [5447](https://github.com/nunit/nunit/issues/5447) Parallel run hangs: ParallelShift left active with no work while NonParallelQueue is paused (shift handover race). Thanks to NUnit Team member [Manfred Brands](https://github.com/manfred-brands) for [PR 5451](https://github.com/nunit/nunit/pull/5451)
* [5434](https://github.com/nunit/nunit/issues/5434) `[Repeat]` attribute loses exception message+stack when an exception is thrown manually. Thanks to NUnit Team member [Manfred Brands](https://github.com/manfred-brands) for [PR 5439](https://github.com/nunit/nunit/pull/5439)
* [5420](https://github.com/nunit/nunit/issues/5420) Numeric underflow when writing message for failed equals assertions of unsigned values with tolerance. Thanks to [Evan Li](https://github.com/Nacl-HCl) for [PR 5476](https://github.com/nunit/nunit/pull/5476)
* [5340](https://github.com/nunit/nunit/issues/5340) The numeric type coercion should include all built-in numeric types. Thanks to NUnit Team member [Steven Weerdenburg](https://github.com/stevenaw) for [PR 5446](https://github.com/nunit/nunit/pull/5446)

### Refactorings

* [5544](https://github.com/nunit/nunit/issues/5544) Add a generic EqualityAdapter&lt;T&gt;. Thanks to NUnit Team member [Manfred Brands](https://github.com/manfred-brands) for [PR 5546](https://github.com/nunit/nunit/pull/5546)
* [5503](https://github.com/nunit/nunit/issues/5503) Clarifying names of action targets. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 5504](https://github.com/nunit/nunit/pull/5504)
* [5501](https://github.com/nunit/nunit/issues/5501) Make loops in Compositeworkitem and Simpleworkitem more intention revealing by wrapping them. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 5502](https://github.com/nunit/nunit/pull/5502)
* [5491](https://github.com/nunit/nunit/issues/5491) Refactor Test.TestType: Add a property for stating IsFixture. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 5492](https://github.com/nunit/nunit/pull/5492)
* [5470](https://github.com/nunit/nunit/issues/5470) Use ITuple interface to access Tuple member values. Thanks to NUnit Team member [Manfred Brands](https://github.com/manfred-brands) for [PR 5499](https://github.com/nunit/nunit/pull/5499)
* [5454](https://github.com/nunit/nunit/issues/5454) Simplify generic type detection checks. Thanks to NUnit Team member [Manfred Brands](https://github.com/manfred-brands) for [PR 5467](https://github.com/nunit/nunit/pull/5467)

### Internal fixes

* [5609](https://github.com/nunit/nunit/issues/5609) Flaky test: TestResultSchemaMatches fails with duplicate test ID. Thanks to [Maneet Arvind Mehta](https://github.com/Maneet7805) for [PR 5611](https://github.com/nunit/nunit/pull/5611)
* [5588](https://github.com/nunit/nunit/issues/5588) There  no longer is a separate Fsharp install. Thanks to NUnit Team member [Manfred Brands](https://github.com/manfred-brands) for [PR 5589](https://github.com/nunit/nunit/pull/5589)
* [5584](https://github.com/nunit/nunit/issues/5584) Re-enable net462 build + tests on Mono under Mac. Thanks to [Neil Colvin](https://github.com/oznetmaster) for [PR 5585](https://github.com/nunit/nunit/pull/5585)
* [5558](https://github.com/nunit/nunit/issues/5558) Remove dependency between build.cake and Directory.Build.props. Thanks to NUnit Team member [Manfred Brands](https://github.com/manfred-brands) for [PR 5559](https://github.com/nunit/nunit/pull/5559)
* [5551](https://github.com/nunit/nunit/issues/5551) Re-enable net462 build + tests on Mono under Linux. Thanks to [Neil Colvin](https://github.com/oznetmaster) for [PR 5552](https://github.com/nunit/nunit/pull/5552)
* [5550](https://github.com/nunit/nunit/issues/5550) Update build to use cake's SymbolPackageFormat flag directly. Thanks to [Sergiu-Daniel Petrache](https://github.com/Serpentina747) for [PR 5575](https://github.com/nunit/nunit/pull/5575)
* [5548](https://github.com/nunit/nunit/issues/5548) Change assembly "Product" to NUnit 5. Thanks to NUnit Team member [Steven Weerdenburg](https://github.com/stevenaw) for [PR 5549](https://github.com/nunit/nunit/pull/5549)
* [5547](https://github.com/nunit/nunit/issues/5547) Reduce TFM hardcoding when building AssemblyConfiguration in Directory.Build.props. Thanks to NUnit Team member [Steven Weerdenburg](https://github.com/stevenaw) for [PR 5465](https://github.com/nunit/nunit/pull/5465)
* [5474](https://github.com/nunit/nunit/issues/5474) Upgrade Windows-specific tests to NET10. Thanks to NUnit Team member [Steven Weerdenburg](https://github.com/stevenaw) for [PR 5475](https://github.com/nunit/nunit/pull/5475)
* [5443](https://github.com/nunit/nunit/issues/5443) Move test data from TestFilterTests.cs into the testdata project. Thanks to NUnit Team member [Steven Weerdenburg](https://github.com/stevenaw) for [PR 5444](https://github.com/nunit/nunit/pull/5444)
* [5418](https://github.com/nunit/nunit/issues/5418) Add NET11 target for the framework tests. Thanks to NUnit Team member [Steven Weerdenburg](https://github.com/stevenaw) for [PR 5465](https://github.com/nunit/nunit/pull/5465)
* [3821](https://github.com/nunit/nunit/issues/3821) Add issue templates. Thanks to NUnit Team member [Steven Weerdenburg](https://github.com/stevenaw) for [PR 5569](https://github.com/nunit/nunit/pull/5569)

### The following issues are marked as breaking changes

None

### Fixes by contributor

These are the people who fixed the issues in this release, with the number of issues and pull requests for each.

| Contributor                                                | Issues | PRs    |
|------------------------------------------------------------|--------|--------|
| [Manfred Brands](https://github.com/manfred-brands)        | 17     | 16     |
| [Steven Weerdenburg](https://github.com/stevenaw)          | 14     | 11     |
| [Terje Sandstrom](https://github.com/OsirisTerje)          | 10     | 8      |
| [Tomek](https://github.com/tomekpaszek)                    | 4      | 4      |
| [Neil Colvin](https://github.com/oznetmaster)              | 2      | 2      |
| [Evan Li](https://github.com/Nacl-HCl)                     | 1      | 1      |
| [Maneet Arvind Mehta](https://github.com/Maneet7805)       | 1      | 1      |
| [Nurullah Türkoğlu](https://github.com/nurullahturkoglu)   | 1      | 1      |
| [Rimaz Saththar](https://github.com/Rimaz17)               | 1      | 1      |
| [Sergiu-Daniel Petrache](https://github.com/Serpentina747) | 1      | 1      |
| [Siddhesh Bhojane](https://github.com/siddheshbhojane13)   | 1      | 1      |
| **Total**                                                  | **53** | **47** |

### Acknowledgements

We want to express our heartfelt gratitude to everyone who has contributed to this release
by reporting bugs, suggesting enhancements, and providing valuable feedback.
Your efforts help make NUnit better for the entire community.

A special thank you to the following reporters for identifying issues:

<table>
<tr>
<td><a href="https://github.com/cpsnowden">Chris S</a></td>
<td><a href="https://github.com/crnhrv">Ciaran H</a></td>
<td><a href="https://github.com/JackUkleja">Jack Ukleja</a></td>
<td><a href="https://github.com/varnk">Ken V</a></td>
</tr>
<tr>
<td><a href="https://github.com/manfred-brands">Manfred Brands</a></td>
<td><a href="https://github.com/mcichonqa">Michał Cichoń</a></td>
<td><a href="https://github.com/nyctef">nyctef</a></td>
<td><a href="https://github.com/provegard">Per Rovegård</a></td>
</tr>
<tr>
<td><a href="https://github.com/rprouse">Rob Prouse</a></td>
<td><a href="https://github.com/romanett">romanett</a></td>
<td><a href="https://github.com/stevenaw">Steven Weerdenburg</a></td>
<td><a href="https://github.com/tannergooding">Tanner Gooding</a></td>
</tr>
<tr>
<td><a href="https://github.com/OsirisTerje">Terje Sandstrom</a></td>
<td><a href="https://github.com/tomekpaszek">Tomek</a></td>
</tr>
</table>

and to the commenters who engaged in discussions and offered further insights:

<table>
<tr>
<td><a href="https://github.com/adamvoss">Adam Voss</a></td>
<td><a href="https://github.com/Iceeman76">Benny Antonsson</a></td>
<td><a href="https://github.com/CharliePoole">CharliePoole</a></td>
<td><a href="https://github.com/cpsnowden">Chris S</a></td>
</tr>
<tr>
<td><a href="https://github.com/Nacl-HCl">Evan Li</a></td>
<td><a href="https://github.com/uecasm">Gavin Lambert</a></td>
<td><a href="https://github.com/JackUkleja">Jack Ukleja</a></td>
<td><a href="https://github.com/jeffijoe">Jeff Hansen</a></td>
</tr>
<tr>
<td><a href="https://github.com/sharpjs">Jeff Sharp</a></td>
<td><a href="https://github.com/jihed-garaouch">jihed garaouch</a></td>
<td><a href="https://github.com/varnk">Ken V</a></td>
<td><a href="https://github.com/Maneet7805">Maneet Arvind Mehta</a></td>
</tr>
<tr>
<td><a href="https://github.com/manfred-brands">Manfred Brands</a></td>
<td><a href="https://github.com/mcichonqa">Michał Cichoń</a></td>
<td><a href="https://github.com/oznetmaster">Neil Colvin</a></td>
<td><a href="https://github.com/nurullahturkoglu">Nurullah Türkoğlu</a></td>
</tr>
<tr>
<td><a href="https://github.com/nyctef">nyctef</a></td>
<td><a href="https://github.com/Code-Grump">Paul "Code Grump" Turner</a></td>
<td><a href="https://github.com/provegard">Per Rovegård</a></td>
<td><a href="https://github.com/plillevold">Peter</a></td>
</tr>
<tr>
<td><a href="https://github.com/ricardorodab">Ricardo Abreu</a></td>
<td><a href="https://github.com/Rimaz17">Rimaz Saththar</a></td>
<td><a href="https://github.com/Serpentina747">Sergiu-Daniel Petrache</a></td>
<td><a href="https://github.com/siddheshbhojane13">Siddhesh Bhojane</a></td>
</tr>
<tr>
<td><a href="https://github.com/stefantinger">stefantinger</a></td>
<td><a href="https://github.com/stevenaw">Steven Weerdenburg</a></td>
<td><a href="https://github.com/tannergooding">Tanner Gooding</a></td>
<td><a href="https://github.com/OsirisTerje">Terje Sandstrom</a></td>
</tr>
<tr>
<td><a href="https://github.com/tomekpaszek">Tomek</a></td>
</tr>
</table>
