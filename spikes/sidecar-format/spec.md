# Which sidecar format survives refactoring and works with .NET tools?

## Decision

Use a disposable .NET library and consumer to choose the simplest XML shape, member identifier and build configuration that keep contracts attached to the right declarations. Determine which source edits require ReScribe to repair references and which continue to work immediately in the editor.

Adjacent XML is the default. A configurable parallel directory must work too. ReScribe migrates the prose automatically and leaves a standard C# `<include>` for each documented member. Agents need human-readable C# signatures and contracts in the sidecar. Compiler output should remain equivalent to the original inline documentation, without extra agent metadata.

An earlier .NET 11 probe found that Roslyn Quick Info and compiler output included a referenced summary, while an unreferenced entry was ignored. A change to XML alone left incremental output stale until the XML was registered as an MSBuild `AdditionalFiles` input. Treat these as observations to reproduce with the proposed format. See Microsoft's [include syntax](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#include) and [documentation output settings](https://learn.microsoft.com/en-us/dotnet/core/project-sdk/msbuild-props#documentationfile).

## Experiment

### Establish the baseline

Copy fixture data from the [round-trip spike](../sidecar-round-trip/spec.md) if available. Otherwise build a library with `Demo.PriceCalculator.SplitEvenly(decimal total, int parts)`, an overload with a different contract, a caller, a partial declaration and an interface with inherited documentation. Include parameters, returns, exceptions and a `cref`. Add one generic method with nullable and `ref` parameters to stress signature rendering and XML escaping. Enable `GenerateDocumentationFile`. Save the inline build output, diagnostics and editor observations.

### Compare identity strategies

Start with this provisional shape. Generate IDs using Roslyn as [MemberCollector](../../src/ReScribe.Core/Roslyn/MemberCollector.cs) does. Generate a readable signature from the symbol and check whether an agent can recover the containing type, overload, parameter names, defaults, modifiers and return type.

```xml
<doc>
  <members>
    <member id="a7f2" name="M:Demo.PriceCalculator.SplitEvenly(System.Decimal,System.Int32)">
      <signature>public static decimal[] SplitEvenly(decimal total, int parts)</signature>
      <documentation>
        <summary>Splits the total and assigns the remainder to the first share.</summary>
      </documentation>
    </member>
  </members>
</doc>
```

```csharp
/// <include file="PriceCalculator.xml" path="doc/members/member[@id='a7f2']/documentation/*" />
```

Compare selectors based on the full documentation ID, a persistent short ID and a readable file-local key with overload disambiguation. Keep the current Roslyn ID available in each variant. The example short ID illustrates syntax only. Check duplicate IDs and copied declarations explicitly.

For each strategy rename a method and a parameter, change a parameter type, add or reorder an overload, move a member between files, rename the source file and delete a member. Start each edit from the same baseline. Record what resolves before repair, what can be repaired from source and sidecar alone, and what needs review. Check the actual contract text against the intended member. A successful build can still attach the wrong contract. Include one pre-existing unrelated XML file at the default destination.

### Follow the strongest candidate through the tools

- Try adjacent and parallel directories, including a relative path with spaces. Compare emitted XML by member and element content, resolved references, warnings and absence of signature metadata. Check that renaming a parameter exposes outdated documentation. Record any difference in compiler validation.
- Check source Quick Info and parameter help, then documentation from a consumer of the built assembly and its XML. Use Roslyn services where a real editor is unavailable and identify the exact surface exercised. Inspect a locally packed library and run a scratch DocFX generation if available. Distinguish reading assembly XML from processing project source.
- Change only a summary in XML. Inspect ordinary incremental build output, the packaged XML and a fresh versus already-open editor view. Compare an unconfigured build against declaring the sidecar as an `AdditionalFiles` input. Use a clean rebuild as the control. Determine whether a glob can cover both placements without capturing unrelated XML.
- If the wrapper breaks a consumer, try one simpler variant with standard documentation children and signature metadata outside the selected nodes. Report the tradeoff in readability, selector length and compatibility.

## Stop condition

Stop once the refactoring comparison identifies a viable selector or a concrete failure for each candidate, and the strongest candidate has a documented compatibility outcome for both placements. Limit work to three ID strategies, two XML shapes and four hours. Mark unavailable tools and unverified behavior explicitly. Do not build an editor extension or a production MSBuild integration.

## Execution guardrails

Keep the spec, scratch projects, copied data, local packages, build artifacts, notes and results inside `spikes/sidecar-format/`. Leave production code, repository configuration and other spikes untouched. All code is strictly throwaway. Use direct builds and tool observations without adding unit tests. Stop at the stated condition.

## Expected output

Write `spikes/sidecar-format/results.md` with the recommended schema, selector and minimum build settings, examples of both placements, a refactoring matrix and a tooling compatibility table. Include exact versions, commands, evidence of stale or misbound documentation, tradeoffs and unresolved risks. Identify a concrete fixture for the [agent consumption spike](../sidecar-consumption/spec.md) and flag any changes needed to the round-trip experiment's provisional format.
