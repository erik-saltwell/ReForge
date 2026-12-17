---
name: rescribe-contracts
description: Discover and use C# APIs in repositories with ReScribe XML sidecars. Use for calling an unfamiliar API, deriving expected behavior or designing black-box scenarios from documented contracts.
metadata:
  rescribe_version: "{{RESCRIBE_VERSION}}"
---

# Read a ReScribe contract

1. List the repository's `*.rescribe.xml` files. Look beside the C# files or in the parallel tree configured by `sidecar_dir` in `rescribe.toml`. Start with a type or one domain word. When a phrase misses, broaden the search and inspect filenames before concluding that an API is missing.

   ```sh
   rg --files -g '*.rescribe.xml'
   rg -i -g '*.rescribe.xml' 'discount'
   ```

2. Read the complete matching `member` entry, including `signature`, `documentation`, parameters, returns and exceptions. Compare overloads and select the signature that accepts the caller's arguments. A search hit alone can pair the right prose with the wrong overload.
3. From a C# `<include>`, resolve `file` relative to that C# file and match the exact `id` in the selector. For `<inheritdoc/>`, follow the member's `inherits` value to the entry with that exact `name`. If the reference is missing or ambiguous, report the gap.
4. Derive expected behavior from the documented contract. Check boundary cases, units, rounding and exact results. Inspect implementation only to answer questions left open or to investigate discrepancies. State any disagreement separately from the expected behavior.
5. Cite the entry you actually read by path and member. Leave files untouched during discovery. Use `rescribe-review` for a requested review of reported conflicts.
