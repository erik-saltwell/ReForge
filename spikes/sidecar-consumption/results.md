# Sidecar consumption by a local coding agent

**Make discovery the first step in agent guidance. Defer a command that requires an exact API name.** This experiment found no reliably successful variant. A guided agent found relevant adjacent XML in three of four sessions, but none of its four answers met all the prespecified expectations. The only complete, grounded answer came from an unguided sidecar with signatures. This is a narrow result for one model and tool set.

## What happened

The [24 session records](observations.md) link to every action, output, answer and prompt token count. Each adjacent variant received two split and two discount prompts. Each parallel variant received one of each. The table sums activity within each row.

| Layout and variant | Sessions | Any relevant clause | Full evidence | Complete answer | Body exposed | Tool calls | Output chars | Prompt tokens |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| A inline | 4 | 0 | 0 | 0 | 0 | 25 | 275 | 3,203 |
| B include, no readable signature | 4 | 1 | 0 | 0 | 1 | 2 | 1,076 | 2,722 |
| C include and signature | 4 | 1 | 1 | 1 | 1 | 27 | 3,402 | 4,017 |
| D C plus guidance | 4 | 3 | 2 | 0 | 2 | 10 | 5,836 | 7,909 |
| E D plus lookup | 4 | 1 | 0 | 0 | 0 | 6 | 242 | 3,871 |
| Dp parallel guidance | 2 | 1 | 0 | 0 | 0 | 2 | 376 | 1,615 |
| Ep parallel guidance and lookup | 2 | 1 | 0 | 0 | 0 | 3 | 214 | 2,237 |

“Any relevant clause” means the default split rule or discount endpoints or exception reached the participant. Full evidence requires the default rule and its correct two-argument declaration, or both endpoints and the exception. A complete answer additionally needs a correct call and all three exact amounts in order, or all four discount outcomes including the promised exception, with support. Answers were reviewed against the [frozen protocol](protocol.json). All body exposures were incidental search matches. Nobody deliberately opened an implementation body. Two answers used the clamp as expected behavior.

- **B versus C.** All four split attempts across these two conditions made zero tool calls. For discounts, [06](traces/06-C-discount.json) searched for “discount” and “percentage” and cited the exception for both outside values. [16](traces/16-B-discount.json) searched only “discount”, saw the endpoints and implementation, and predicted clamping. The difference arose during search. Evidence for a causal benefit from signatures is insufficient.
- **C versus D.** Guidance encouraged retrieval on the split task. [02](traces/02-D-split.json) saw the default summary and the wrong overload’s declaration together. [15](traces/15-D-split.json) recovered after two failed searches by listing files and reading the XML. It alone called the correct overload, but gave “approximately 3.33” without specifying the first share of 3.34. For discounts, [10](traces/10-D-discount.json) cited the documented exception and still treated the clamp as the expected behavior. [18](traces/18-D-discount.json) cited files it had listed but never read.
- **D versus E.** Only [04](traces/04-E-split.json) and [23](traces/23-Ep-discount.json) invoked lookup across the six eligible sessions. All three calls used invented names, including `DistributeMoney.DefaultPolicy`. None returned a contract. [20](traces/20-E-discount.json) proposed a command without running it. The smaller outputs in E reflect failed retrieval. Whether lookup helps when the user supplies a known name remains open.
- **Parallel placement.** Both split sessions retrieved a summary in `docs/` without the matching declaration. Neither discount session retrieved the contract. [24](traces/24-Dp-discount.json) invented file paths and line numbers. These four observations do not establish a layout preference.

Eight sessions never invoked a tool. Two other sessions each made 24 unsuccessful literal searches in one batch. All unguided variants presented the same initial messages and tools, yet some initial searches varied even with a shared seed. Differences before seeing any file cannot be attributed to its format. Tool output characters include unsuccessful responses. Prompt tokens sum Ollama's reported `prompt_eval_count` over all requests including repeated context. Neither measure supports a claim about overall cost savings.

## Implication for ReScribe

Retain the readable signatures and the agreed default layout. Try short guidance that tells an agent how to recover from a missed search and how to separate intended behavior from observed behavior. This revision is a recommendation derived from failures and has not been evaluated.

> List the repository’s *.rescribe.xml files before guessing a type name. Search a single domain term. Read the entire matching member, including its signature, parameters and exceptions, before choosing an overload. Derive expected behavior from that entry. Report contradictory code separately. Cite only entries you opened.

A command that lists candidates or searches contract text could address the observed failures. The spike only tried exact lookup and found no reason to require it. Recheck guidance with the intended coding agent before promising dependable discovery. These sessions measure neither model training exposure nor the behavior of a full IDE or general coding harness.

## Method and audit

[Fixture generator](fixtures.py) creates small independent trees with a similar preview type, a policy overload and a deliberate disagreement between a throwing contract and clamping implementation. The fixture uses the [format experiment's](../sidecar-format/spec.md) short ID, readable signature, `*.rescribe.xml` and `documentation/*` selector. B omits the readable signature and retains the same wrapper. All seven trees built with .NET SDK 11.0.100 and documentation output enabled, suppressing CS1591 for undocumented scaffolding. Parsed members, child tags, attributes and prose matched the inline baseline for all four methods.

The [runner](run.py) sent separate stateless message lists to Ollama 0.40.22 on localhost with `qwen2.5:14b-instruct` Q4_K_M (digest prefix `7cdf5a0187d5`). Each session had a 16,384-token context, up to nine requests, 850 generated tokens per request and temperature 0.3. Matched seeds were 173 and 421, then 173 for parallel. The ordered prompts, expected answers, system text and settings are in [protocol.json](protocol.json). No other participant data, workspace, network, shell or answers were exposed. The same four model tools listed files, searched literal substrings, read line ranges or invoked an allowlisted command. Only E and Ep installed the disposable [lookup script](lookup.py) in the fixture. I separately checked that querying the actual SplitEvenly name returns both overloads.

The runner injected the exact fixture AGENTS.md into the system message for D and E. D received this paragraph.

> For API behavior, read the *.rescribe.xml contracts beside the C# files under src/ first. Match the full C# signature to select an overload. If starting from a C# include, follow its file relative to the source and match the member id in its path. Use the documented contract for expected behavior. Consult the implementation only for questions the contract leaves open and flag any disagreement.

E additionally received the following.

> For targeted retrieval, run python3 lookup.py Type or python3 lookup.py Type.Method. The command returns matching signatures and contracts, including overloads.

Dp and Ep replaced “beside the C# files under src/” with “under docs/ in a tree parallel to src/”. Traces record guide length, system message hash and protocol hash. [inspect_runs.py](inspect_runs.py) verifies the hashes from the generated trees. Sessions 21–24 initially reused adjacent layouts due to a routing error. All four were [excluded](excluded-adjacent/) before analysis and the four intended slots ran with corrected routing. Original D/E system hash prefixes were `6f6b48770b3c` and `1ccc1cdad174`. Corrected Dp/Ep prefixes were `e74a5aca1434` and `8a36d57d6c4a`. Only the 20 adjacent and four parallel traces in [traces](traces/) contribute to the table.

## Reproduction

From this spike directory run `python3 fixtures.py` once if the generated trees are absent, then `python3 inspect_runs.py` to inspect recorded evidence without model calls. For fresh sessions copy only `fixtures.py`, `lookup.py`, `protocol.json`, `run.py` and `inspect_runs.py` into an empty subdirectory of this spike. With the same model installed and Ollama listening locally, run the following there. The runner skips recorded session numbers.

```sh
python3 fixtures.py
python3 run.py
python3 inspect_runs.py
```
