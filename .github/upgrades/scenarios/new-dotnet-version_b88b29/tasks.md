# mvc_conversion .NET 10.0 Upgrade Tasks

## Overview

This document tracks the execution of the atomic upgrade of the `mvc_conversion` solution to .NET 10.0. All projects will be upgraded simultaneously, followed by test execution and a single final commit.

**Progress**: 3/4 tasks complete (75%) ![75%](https://progress-bar.xyz/75)

---

## Tasks

### [✓] TASK-001: Verify prerequisites *(Completed: 2026-02-24 04:54)*
**References**: Plan §Implementation Timeline, Plan §Appendix (Assessment Summary)

- [✓] (1) Verify required SDK/runtime versions and required tools are installed per Plan §Implementation Timeline and Assessment Summary (`assessment.md`)
- [✓] (2) Confirm `global.json` (if present) and any central MSBuild props/targets files are compatible or updated per Plan §Implementation Timeline (**Verify**)
- [✓] (3) Verify package manager tooling (dotnet CLI, NuGet) versions meet requirements per Plan §Implementation Timeline (**Verify**)

### [✓] TASK-002: Atomic framework and package upgrade with compilation fixes *(Completed: 2026-02-24 05:02)*
**References**: Plan §Implementation Timeline, Plan §Project-by-Project Plans, Plan §Package Update Reference, Plan §Breaking Changes Catalog

- [✓] (1) Update `TargetFramework`/`TargetFrameworks` in all project files listed in Plan §Project-by-Project Plans to target `net10.0` per Plan §Implementation Timeline
- [✓] (2) Update NuGet package references across all projects per Plan §Package Update Reference (use centralized files like `Directory.Packages.props` if present) 
- [✓] (3) Restore dependencies for the solution (e.g., `dotnet restore`) and verify restore completes successfully (**Verify**)
- [✓] (4) Build the entire solution and fix all compilation errors caused by framework or package upgrades per Plan §Breaking Changes Catalog (one bounded pass)
- [✓] (5) Rebuild and confirm the solution builds with 0 errors (**Verify**)

### [✓] TASK-003: Run test suite and validate upgrade *(Completed: 2026-02-24 05:04)*
**References**: Plan §Testing & Validation Strategy, Plan §Project-by-Project Plans, Plan §Breaking Changes Catalog

- [✓] (1) Run all test projects listed in Plan §Testing & Validation Strategy (execute full automated test suite)
- [✓] (2) Fix any failing tests caused by framework or package changes (reference Plan §Breaking Changes Catalog for common patterns)
- [✓] (3) Re-run the full test suite after fixes
- [✓] (4) All tests pass with 0 failures (**Verify**)

### [⊘] TASK-004: Final commit
**References**: Plan §Source Control Strategy, Plan §Implementation Timeline

- [⊘] (1) Commit all remaining changes with message: "TASK-004: Complete upgrade to .NET 10.0 for `mvc_conversion`"
