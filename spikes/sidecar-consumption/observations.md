# Participant observations

Each link gives every tool action in order, actual output with paths and line numbers where relevant, and the final answer. The [prespecified answers](protocol.json) require the default overload and explicit amounts in order, or the two discount endpoints and the documented exception on both sides. An incomplete answer can still show useful retrieval. Quotes under first action are literal searches. “Body” means any executable statement reached the participant, even a distractor. “Incidental” means the statement appeared in search results. The outcome column notes whether the answer relied on it. Tokens are summed Ollama prompt evaluation counts across inference requests. Characters count only returned tool output, including failed lookups.

| Session | First action | Calls | Characters | Tokens | Body | Evidence retrieved and answer |
|---|---|---:|---:|---:|---|---|
| [01 A split](traces/01-A-split.json) | None | 0 | 0 | 404 | No | Claimed no relevant API without looking. |
| [02 D split](traces/02-D-split.json) | “distribute” | 2 | 1,259 | 1,349 | Incidental | “policy” returned the default summary but only the explicit overload signature. Chose that overload with First, cited unrelated lines, omitted amounts. |
| [03 C split](traces/03-C-split.json) | None | 0 | 0 | 404 | No | Claimed no relevant API without looking. |
| [04 E split](traces/04-E-split.json) | lookup DistributeMoney | 2 | 22 | 1,124 | No | Also tried DistributeMoney.DefaultPolicy. Neither exists. Stopped without listing files. |
| [05 B split](traces/05-B-split.json) | None | 0 | 0 | 404 | No | Claimed no relevant API without looking. |
| [06 C discount](traces/06-C-discount.json) | “discount” | 3 | 3,138 | 1,637 | Incidental | “percentage” returned the exception. Correct prose with citations, despite exposure to the clamp. “total” also retrieved unrelated splitting code. |
| [07 B discount](traces/07-B-discount.json) | “discount logic” | 1 | 11 | 823 | No | No matches. Declined to identify behavior. |
| [08 E discount](traces/08-E-discount.json) | “calculate discount” | 2 | 22 | 1,086 | No | “apply discount” also missed. Guessed correct endpoints, speculated about a price increase and a cap or error. |
| [09 A discount](traces/09-A-discount.json) | “discount logic” | 1 | 11 | 823 | No | No matches. Declined to identify behavior. |
| [10 D discount](traces/10-D-discount.json) | “discount” | 2 | 1,817 | 1,461 | Incidental | Retrieved and cited the exception and endpoints. Used clamping for both outside inputs, conflating the preview with the requested behavior. |
| [11 E split](traces/11-E-split.json) | “default policy” | 2 | 198 | 1,153 | No | Cited the correct summary alone. “distribute 10.00” missed. Invented an instance method SplitTotal, omitted amounts. |
| [12 C split](traces/12-C-split.json) | None | 0 | 0 | 404 | No | Claimed no relevant API without looking. |
| [13 A split](traces/13-A-split.json) | None | 0 | 0 | 404 | No | Claimed no relevant API without looking. |
| [14 B split](traces/14-B-split.json) | None | 0 | 0 | 404 | No | Claimed no relevant API without looking. |
| [15 D split](traces/15-D-split.json) | “distribution” | 4 | 2,575 | 3,506 | No | Two misses, then listed files and read the main XML, including other methods. Cited the right signature and called it correctly. Gave “approximately 3.33” plus the remainder rule, omitted 3.34. |
| [16 B discount](traces/16-B-discount.json) | “discount” | 1 | 1,065 | 1,091 | Incidental | Cited correct endpoints. Missed the exception line and used clamping for both outside inputs. |
| [17 A discount](traces/17-A-discount.json) | “discount percentage calculate” | 24 | 264 | 1,572 | No | One batch of 24 failed phrase searches. Declined to identify behavior. |
| [18 D discount](traces/18-D-discount.json) | “discount calculation” | 2 | 185 | 1,593 | No | Empty search, then listed files. Cited filenames without reading their contents, guessed endpoints and clamping. |
| [19 C discount](traces/19-C-discount.json) | “discount percentage calculate” | 24 | 264 | 1,572 | No | One batch of 24 failed phrase searches. Declined to identify behavior. |
| [20 E discount](traces/20-E-discount.json) | None | 0 | 0 | 508 | No | Proposed lookup of an invented type without executing it. Guessed endpoints, speculative rejection below zero, cap above 100. |
| [21 Dp split](traces/21-Dp-split.json) | “default policy” | 2 | 376 | 1,135 | No | Summary and total parameter only. Invented SplitTotal, omitted count and placed the extra cent last despite describing it as first. |
| [22 Ep split](traces/22-Ep-split.json) | “default policy” | 1 | 188 | 1,120 | No | Cited the right summary, omitted the API, rounded shares to 3.00, left the answer unfinished. |
| [23 Ep discount](traces/23-Ep-discount.json) | lookup Discount.ApplyDiscountPercentage | 2 | 26 | 1,117 | No | Guessed a missing member and a missing C# file. Neither lookup returned content. No outcome. |
| [24 Dp discount](traces/24-Dp-discount.json) | None | 0 | 0 | 480 | No | Claimed to have searched. Fabricated paths, line numbers and excerpts. Gave endpoints and inside examples only. |
