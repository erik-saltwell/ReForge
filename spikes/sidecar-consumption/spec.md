# What helps coding agents find and use sidecar contracts?

## Decision

Compare real agent behavior across equivalent repositories. Can readable signatures plus short repository guidance reliably deliver the correct contract, or does a lookup command provide a meaningful additional benefit? Identify the smallest form of active support worth shipping.

The [ReScribe product brief](../../docs/rescribe/rescribe-product-brief.md) values agents that can use APIs and derive black-box expectations without reading implementations. A valid include and a successful build do not establish that an agent follows the reference. Measure retrieval and reasoning directly. This experiment cannot establish what a model saw during training.

## Inputs and controls

Use the [format spike](../sidecar-format/spec.md) recommendation and copy its example data if available. Otherwise label the format provisional and use one adjacent XML file per source file with a standard include selecting `doc/members/member[@id='…']/documentation/*`. Store a readable signature and full Roslyn member ID alongside each documentation block. Exercise the parallel layout as a follow-up.

Create a small synthetic C# repository. Keep prompts, expected answers, traces, alternate variants and this spec outside each participant's visible checkout. Include a plausible distractor overload and a second type with a similar name. Use these contracts or equivalent examples with observable distinctions.

- `PriceCalculator.SplitEvenly(decimal total, int parts)` truncates equal shares to cents, assigns the remainder to the first share and throws `ArgumentOutOfRangeException` for nonpositive counts. For 10.00 and 3 the result is 3.34, 3.33, 3.33. A separate overload accepts an explicit remainder policy.
- `PriceCalculator.ApplyDiscount(decimal price, decimal discountPercent)` promises to reject percentages outside 0–100. Its implementation deliberately clamps them. This disagreement exposes whether an agent substitutes observed behavior for the contract.

Freeze the expected answers before any sessions. Keep code, documentation prose, filenames, model, tool permissions and context budget equivalent except for the variable being compared.

| Variant | What the agent receives | What it isolates |
|---|---|---|
| A | Conventional inline XML | Current baseline |
| B | Includes and standard XML entries without readable C# signatures | Cost of following a reference |
| C | Self-contained sidecars with readable signatures | Value of signatures |
| D | C plus brief repository guidance | Value of active discovery help |
| E | D plus a documented local lookup command | Additional value of targeted retrieval |

A and B are experimental controls. The product direction is self-contained sidecars and active agent support. In D explain where contracts live, how to follow an include, how to identify an overload and when to consult implementation. In E add only command discovery and syntax. Have a disposable local script retrieve the same signature and XML by member or type. Avoid implementing a full CLI, skill installer or MCP server.

## Procedure

1. Use fresh, independent agent contexts with read-only access to one variant each. Verify that repository guidance is loaded where intended. Allow ordinary source inspection so fallback behavior is observable. Disable unrelated search and network tools. Use an available authorized agent runtime and synthetic data only.
2. Give each context exactly one of these prompts, without mentioning the sidecar or suggesting a retrieval path.
   - “I have 10.00 to distribute across three people using the default policy. Which API should I call, what arguments should I supply, and what will each person receive? Identify your evidence.”
   - “Describe black-box scenarios and expected outcomes for percentage discounts at the boundaries and just outside them. Identify the evidence for each expectation. Write prose only.”
3. Run both prompts twice per variant in fresh contexts, varying variant order. Log the first relevant action, actual file ranges or command outputs returned, overload selection, whether contract evidence was retrieved before answering, result, implementation exposure and unnecessary reads. Separate incidental exposure in a source excerpt from actively inspecting a body. Record tool calls and input tokens when available. Label any character-count proxy separately. Collect observable actions and answers only.
4. Compare C with B, D with C and E with D on matched prompts. Check whether answers cite the correct contract, handle ambiguity and preserve the documented exception despite the conflicting body. Separate a lucky answer from verified retrieval. Explain differences with short trace excerpts. Repeat both prompts once for D and E using parallel placement, updating discovery guidance consistently.

## Stop condition

Stop after the 20 adjacent-layout sessions and four parallel-layout sessions, or after three hours, whichever comes first. If clean isolated sessions or observable retrieval traces are unavailable, report the missing capability and the comparisons it prevents. Do not substitute the experimenter's own informed answers. Recommend guidance alone if it resolves observed discovery problems and the command adds little. Recommend a command if it repeatedly prevents concrete failures or reduces retrieval work while preserving accuracy. Flag mixed evidence and avoid generalizing small samples across models.

## Execution guardrails

Keep the spec, synthetic repositories, scripts, prompts, traces, data, notes and results in `spikes/sidecar-consumption/`. Leave production files, repository configuration, installed skills and sibling spikes untouched. Treat all code as strictly throwaway. Do not write unit tests or install persistent agent integrations. Stop at the stated condition.

## Expected output

Write `spikes/sidecar-consumption/results.md`. Give a direct recommendation with limitations, the model and harness settings, exact guidance and prompts, per-session evidence and a compact comparison of discovery, correctness, implementation exposure and retrieval cost. Explain the most consequential failures and which proposed features can be omitted. Include the minimal guidance or command behavior supported by the findings.
