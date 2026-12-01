## NUnit3 Test Adapter for Visual Studio and Dotnet - Version 6.4.0 - December 3, 2026

There are 24 issues fixed in this release.

This is mainly a bug fix release. Most of the fixes make it possible to select and filter tests whose names contain
spaces, parentheses, escaped characters or other special characters, both in Visual Studio Test Explorer and with
`dotnet test --filter`, under VSTest and Microsoft.Testing.Platform (MTP).

The main new feature makes the adapter work better with AI coding agents. When the adapter detects that an agent runs the tests,
it keeps the output short and to the point: output is shown only for failing tests, and stack traces leave out NUnit's
internal frames. This saves the agent time and context. Every setting can still be set explicitly, with or without an agent.

### Enhancements

* [1515](https://github.com/nunit/nunit3-vs-adapter/issues/1515) Output settings for AI agents, aligned with Microsoft.Testing.Platform. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1554](https://github.com/nunit/nunit3-vs-adapter/pull/1554)
* [367](https://github.com/nunit/nunit3-vs-adapter/issues/367) Run TearDowns on VS Cancel Test Run. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1556](https://github.com/nunit/nunit3-vs-adapter/pull/1556)

### Bug fixes

* [1558](https://github.com/nunit/nunit3-vs-adapter/issues/1558) Standard output from a failing OneTimeSetUp or OneTimeTearDown is never shown. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1559](https://github.com/nunit/nunit3-vs-adapter/pull/1559)
* [1531](https://github.com/nunit/nunit3-vs-adapter/issues/1531) UseHierarchyProperty: Test Explorer shows Not Run for tests whose results have other managed names than discovery. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1532](https://github.com/nunit/nunit3-vs-adapter/pull/1532)
* [1529](https://github.com/nunit/nunit3-vs-adapter/issues/1529) UseHierarchyProperty: Test Explorer loses tests that share ManagedType and ManagedMethod. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1530](https://github.com/nunit/nunit3-vs-adapter/pull/1530)
* [1527](https://github.com/nunit/nunit3-vs-adapter/issues/1527) Filter with unescaped parentheses crashes the test host under MTP, and fails under VSTest. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1528](https://github.com/nunit/nunit3-vs-adapter/pull/1528)
* [1513](https://github.com/nunit/nunit3-vs-adapter/issues/1513) NUnit3TestAdapter 6.3.1: `[TestCase]` with enum parameter appears twice in Visual Studio Test Explorer (MTP). Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1514](https://github.com/nunit/nunit3-vs-adapter/pull/1514)
* [1501](https://github.com/nunit/nunit3-vs-adapter/issues/1501) Out of Memory Crash when Test Names Have No Closing Parenthesis. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1502](https://github.com/nunit/nunit3-vs-adapter/pull/1502) and [PR 1523](https://github.com/nunit/nunit3-vs-adapter/pull/1523)
* [1490](https://github.com/nunit/nunit3-vs-adapter/issues/1490) Test names with a space before the argument list cannot be executed: `Unexpected FQN ... in selection expression`. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1523](https://github.com/nunit/nunit3-vs-adapter/pull/1523)
* [1488](https://github.com/nunit/nunit3-vs-adapter/issues/1488) `FullyQualifiedName` filters containing escaped operators (`\=`, `\&`, `\|`, `\!`, `\~`, `\\`) are discovered but never executed. Thanks to [Iggy](https://github.com/PanzerFowst) for [PR 1489](https://github.com/nunit/nunit3-vs-adapter/pull/1489), and to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1523](https://github.com/nunit/nunit3-vs-adapter/pull/1523)
* [1437](https://github.com/nunit/nunit3-vs-adapter/issues/1437) Filtering on testname doesn't work in version 6.0.0+. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1555](https://github.com/nunit/nunit3-vs-adapter/pull/1555)
* [1349](https://github.com/nunit/nunit3-vs-adapter/issues/1349) [MTP] Filter string includes unrecognized escape sequence. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1502](https://github.com/nunit/nunit3-vs-adapter/pull/1502)
* [1197](https://github.com/nunit/nunit3-vs-adapter/issues/1197) Applying [Explicit] and [Ignore] Attributes to Test Class with Custom Category Ignores All Tests in Category. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1533](https://github.com/nunit/nunit3-vs-adapter/pull/1533)
* [1097](https://github.com/nunit/nunit3-vs-adapter/issues/1097) NUnit test adapter does not detect test cases that contain ")." in a string. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1526](https://github.com/nunit/nunit3-vs-adapter/pull/1526)
* [876](https://github.com/nunit/nunit3-vs-adapter/issues/876) TestFilter does not support test cases with spaces and special characters. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1523](https://github.com/nunit/nunit3-vs-adapter/pull/1523)
* [817](https://github.com/nunit/nunit3-vs-adapter/issues/817) [Azure Devops Pipeline]: Error re-running test with TestCase Attribute. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1528](https://github.com/nunit/nunit3-vs-adapter/pull/1528)
* [782](https://github.com/nunit/nunit3-vs-adapter/issues/782) Test not run with IEnumerable tuple arguments from TestCaseSource. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1526](https://github.com/nunit/nunit3-vs-adapter/pull/1526)
* [761](https://github.com/nunit/nunit3-vs-adapter/issues/761) Why TestCase with "\uffff" argument doesn't work?. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1502](https://github.com/nunit/nunit3-vs-adapter/pull/1502) and [PR 1524](https://github.com/nunit/nunit3-vs-adapter/pull/1524)
* [742](https://github.com/nunit/nunit3-vs-adapter/issues/742) Tests with some characters in the name do not work very well. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1524](https://github.com/nunit/nunit3-vs-adapter/pull/1524)
* [729](https://github.com/nunit/nunit3-vs-adapter/issues/729) TestFixture with TestName displayed twice in TestExplorer. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1532](https://github.com/nunit/nunit3-vs-adapter/pull/1532)
* [677](https://github.com/nunit/nunit3-vs-adapter/issues/677) TestCaseSource error with dotnet test --filter, but works fine in VS and without filter. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1528](https://github.com/nunit/nunit3-vs-adapter/pull/1528)
* [654](https://github.com/nunit/nunit3-vs-adapter/issues/654) TestCaseAttribute Attribute value altering Test Explorer grouping behaviour. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1526](https://github.com/nunit/nunit3-vs-adapter/pull/1526)
* [623](https://github.com/nunit/nunit3-vs-adapter/issues/623) TFS cant rerun failed tests when using TestFixtureSource attribute. Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1528](https://github.com/nunit/nunit3-vs-adapter/pull/1528)

### Refactorings

* [1487](https://github.com/nunit/nunit3-vs-adapter/issues/1487) Remove dead code: EmbeddedAssemblyResolution.cs (Mono.Cecil embedding behind never-defined `#if ENABLED`). Thanks to NUnit Team member [Terje Sandstrom](https://github.com/OsirisTerje) for [PR 1494](https://github.com/nunit/nunit3-vs-adapter/pull/1494)

### The following issues are marked as breaking changes

* Microsoft.NET.Test.Sdk 18.10 or newer is required. The adapter now uses Microsoft.Testing.Extensions.VSTestBridge 2.5.3,
  which depends on Microsoft.TestPlatform.ObjectModel 18.10.1. With Microsoft.NET.Test.Sdk 18.9.0 the test host fails with a
  `TypeLoadException`.

### Acknowledgements

We want to express our heartfelt gratitude to everyone who has contributed to this release
by reporting bugs, suggesting enhancements, and providing valuable feedback.
Your efforts help make NUnit better for the entire community.

A special thank you to the following reporters for identifying issues:

<table>
<tr>
<td><a href="https://github.com/TheXby">Anton Ilyin</a></td>
<td><a href="https://github.com/Braedon-Wooding-Displayr">Braedon Wooding</a></td>
<td><a href="https://github.com/cbersch">Christoph Bersch</a></td>
<td><a href="https://github.com/Denis535">Denis</a></td>
</tr>
<tr>
<td><a href="https://github.com/denvermadsen">Denver Madsen</a></td>
<td><a href="https://github.com/dhrumil0902">dhrumil0902</a></td>
<td><a href="https://github.com/alkampfergit">Gian Maria</a></td>
<td><a href="https://github.com/goblinmaks">goblinmaks</a></td>
</tr>
<tr>
<td><a href="https://github.com/icemanfresh">icemanfresh</a></td>
<td><a href="https://github.com/PanzerFowst">Iggy</a></td>
<td><a href="https://github.com/appel1">Johan Appelgren</a></td>
<td><a href="https://github.com/ovebastiansen">Ove Bastiansen</a></td>
</tr>
<tr>
<td><a href="https://github.com/plainionist">plainionist</a></td>
<td><a href="https://github.com/OsirisTerje">Terje Sandstrom</a></td>
<td><a href="https://github.com/tom-englert">tom-englert</a></td>
<td><a href="https://github.com/Xaiden">Xaiden</a></td>
</tr>
</table>

and to the commenters who engaged in discussions and offered further insights:

<table>
<tr>
<td><a href="https://github.com/amaltinsky">amaltinsky</a></td>
<td><a href="https://github.com/Evangelink">Amaury Levé</a></td>
<td><a href="https://github.com/NastassiaDzianisava">Anastasia Denisova</a></td>
<td><a href="https://github.com/TheXby">Anton Ilyin</a></td>
</tr>
<tr>
<td><a href="https://github.com/zhaparoff">Anton Zhaparov</a></td>
<td><a href="https://github.com/Braedon-Wooding-Displayr">Braedon Wooding</a></td>
<td><a href="https://github.com/CharliePoole">CharliePoole</a></td>
<td><a href="https://github.com/ChrisMaddock">Chris Maddock</a></td>
</tr>
<tr>
<td><a href="https://github.com/cbersch">Christoph Bersch</a></td>
<td><a href="https://github.com/ciconq">ciconq</a></td>
<td><a href="https://github.com/dannypike">Dan Pike</a></td>
<td><a href="https://github.com/davidknapman-cl">David Knapman</a></td>
</tr>
<tr>
<td><a href="https://github.com/Denis535">Denis</a></td>
<td><a href="https://github.com/dhrumil0902">dhrumil0902</a></td>
<td><a href="https://github.com/Grevor">Erik Nyström</a></td>
<td><a href="https://github.com/chromigo">Eugene</a></td>
</tr>
<tr>
<td><a href="https://github.com/felipepessoto">Felipe Pessoto</a></td>
<td><a href="https://github.com/nojaf">Florian Verdonck</a></td>
<td><a href="https://github.com/alkampfergit">Gian Maria</a></td>
<td><a href="https://github.com/goblinmaks">goblinmaks</a></td>
</tr>
<tr>
<td><a href="https://github.com/icemanfresh">icemanfresh</a></td>
<td><a href="https://github.com/PanzerFowst">Iggy</a></td>
<td><a href="https://github.com/jake8787">jake8787</a></td>
<td><a href="https://github.com/johnmwright">John Wright</a></td>
</tr>
<tr>
<td><a href="https://github.com/ankostis">Kostis Anagnostopoulos</a></td>
<td><a href="https://github.com/Laniusexcubitor">Laniusexcubitor</a></td>
<td><a href="https://github.com/MaceWindu">MaceWindu</a></td>
<td><a href="https://github.com/MaxB504">MaxB504</a></td>
</tr>
<tr>
<td><a href="https://github.com/mikkelbu">Mikkel Nylander Bundgaard</a></td>
<td><a href="https://github.com/ovebastiansen">Ove Bastiansen</a></td>
<td><a href="https://github.com/Smaug123">Patrick Stevens</a></td>
<td><a href="https://github.com/plainionist">plainionist</a></td>
</tr>
<tr>
<td><a href="https://github.com/stevenaw">Steven Weerdenburg</a></td>
<td><a href="https://github.com/OsirisTerje">Terje Sandstrom</a></td>
<td><a href="https://github.com/tom-englert">tom-englert</a></td>
<td><a href="https://github.com/ThisFunctionalTom">Tomas Leko</a></td>
</tr>
<tr>
<td><a href="https://github.com/Youssef1313">Youssef Victor</a></td>
<td><a href="https://github.com/zsbolgar">zsbolgar</a></td>
</tr>
</table>
