# PharmaCare .NET Framework 4.8 to .NET 10.0 Upgrade Tasks

## Overview

This document tracks the execution of the PharmaCare Windows Forms application upgrade from .NET Framework 4.8 to .NET 10.0. The single project will be upgraded in one atomic operation using the All-At-Once strategy.

**Progress**: 1/2 tasks complete (50%) ![0%](https://progress-bar.xyz/50)

---

## Tasks

### [✓] TASK-001: Verify prerequisites *(Completed: 2026-03-07 15:04)*
**References**: Plan §Phase 0, Plan §Prerequisites Verification

- [✓] (1) Verify .NET 10.0 SDK installed per Plan §Prerequisites Verification
- [✓] (2) .NET 10.0 SDK is present (**Verify**)
- [✓] (3) Verify Windows Desktop workload available per Plan §Prerequisites Verification
- [✓] (4) Windows Desktop workload installed (**Verify**)

---

### [▶] TASK-002: Atomic framework and package upgrade
**References**: Plan §Phase 1, Plan §Detailed Execution Steps, Plan §Package Update Reference, Plan §Breaking Changes Catalog

- [✓] (1) Convert PharmaCare.csproj to SDK-style format per Plan §Step 1
- [✓] (2) Project file uses SDK-style format (**Verify**)
- [✓] (3) Update TargetFramework to net10.0-windows and enable Windows Forms support per Plan §Step 2
- [✓] (4) TargetFramework set to net10.0-windows (**Verify**)
- [✓] (5) Update package references per Plan §Package Update Reference (remove 5 packages, upgrade 4 packages, add System.Drawing.Common)
- [✓] (6) All package references updated (**Verify**)
- [✓] (7) Restore dependencies using `dotnet restore PharmaCare.csproj`
- [✓] (8) All dependencies restored successfully (**Verify**)
- [▶] (9) Build solution to identify errors using `dotnet build PharmaCare.csproj`
- [ ] (10) Fix all compilation errors found per Plan §Breaking Changes Catalog
- [ ] (11) Rebuild solution to verify fixes using `dotnet build PharmaCare.csproj`
- [ ] (12) Solution builds with 0 errors (**Verify**)
- [ ] (13) Commit changes with message: "TASK-002: Upgrade PharmaCare to .NET 10.0"

---





