# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

A training fork of the **Gilded Rose Refactoring Kata**. The task is to refactor a
deliberately tangled inventory system *safely* — and eventually add the "Conjured"
items feature — without changing any existing observable behavior. Only the C#
variant (.NET 10, xUnit) exists here.

The two source-of-truth documents are [GildedRoseRequirements.md](GildedRoseRequirements.md)
(the business spec) and [texttests/ThirtyDays/stdout.gr](texttests/ThirtyDays/stdout.gr)
(the golden master). **They do not fully agree** — the spec describes Conjured items,
but the code does not implement them yet, so the golden master reflects the *unimplemented*
behavior. Read the spec against the code; don't assume either is complete.

## Hard constraints

- **The golden master is the law.** [scripts/golden-master-check.sh](scripts/golden-master-check.sh)
  runs the 30-day simulation and diffs it byte-for-byte against the fixture. Any behavior
  change — even fixing an apparent bug — fails this check and CI. Behavior changes are
  agreed *first*, then the fixture is regenerated deliberately (see [texttests/README.md](texttests/README.md)).
  Never hand-edit `stdout.gr` to make a check pass.
- **Do not alter `Item` or the `Items` property.** Per the spec, the `Item` class
  ([csharp/GildedRose/Item.cs](csharp/GildedRose/Item.cs)) and the `Items` property are
  off-limits — refactor `UpdateQuality` and add new code around them instead. You *may*
  make `UpdateQuality`/`Items` static.
- The shipped unit tests are intentionally thin. Characterization tests in
  [csharp/GildedRoseTests/GildedRoseTest.cs](csharp/GildedRoseTests/GildedRoseTest.cs)
  pin current behavior; the approval test ([ApprovalTest.cs](csharp/GildedRoseTests/ApprovalTest.cs))
  captures full 30-day console output via Verify.Xunit.

## Commands

Run from the repo root. The golden-master script is bash — on Windows use Git Bash.

```bash
# Build (analyzers run on build; see below)
dotnet build csharp/GildedRose.sln

# All tests (unit + characterization + approval)
dotnet test csharp/GildedRose.sln

# A single test by name
dotnet test csharp/GildedRose.sln --filter "FullyQualifiedName~Backstage_IncreasesFaster"

# Run the simulation for N days (arg is days; internally N+1 rows are printed)
dotnet run --project csharp/GildedRose -- 30

# Golden-master check (must pass to merge)
./scripts/golden-master-check.sh csharp
```

CI ([.github/workflows/ci.yml](.github/workflows/ci.yml)) runs `dotnet test` + the
golden-master check on every PR. Green CI is the merge condition.

## Testing notes

- The approval test uses **Verify.Xunit**. On a mismatch it writes `*.received.txt`
  next to `*.verified.txt`; the test fails until you reconcile them. Only promote a
  `.received.txt` to `.verified.txt` when the behavior change is intended — and then the
  golden master must be regenerated too, since both capture the same 30-day output.
- The golden-master script normalizes CRLF→LF before diffing, so line endings won't
  cause false failures. It runs the program in **Release** configuration.

## Analyzers & style

[csharp/Directory.Build.props](csharp/Directory.Build.props) applies to both projects:
built-in .NET analyzers (Recommended level) plus Roslynator analyzers, all analyzer-only
NuGet packages. Rule severities live in [csharp/.editorconfig](csharp/.editorconfig).
CA1707 (no underscores in names) is disabled for the test project because underscored
xUnit method names are the intended convention. Analyzer warnings do not fail the build.
