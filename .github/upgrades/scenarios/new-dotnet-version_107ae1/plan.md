# PharmaCare .NET Framework 4.8 to .NET 10.0 Upgrade Plan

## Table of Contents

- [Executive Summary](#executive-summary)
- [Migration Strategy](#migration-strategy)
- [Detailed Dependency Analysis](#detailed-dependency-analysis)
- [Implementation Timeline](#implementation-timeline)
- [Detailed Execution Steps](#detailed-execution-steps)
- [Project-by-Project Migration Plans](#project-by-project-migration-plans)
- [Package Update Reference](#package-update-reference)
- [Breaking Changes Catalog](#breaking-changes-catalog)
- [Risk Management](#risk-management)
- [Testing & Validation Strategy](#testing--validation-strategy)
- [Complexity & Effort Assessment](#complexity--effort-assessment)
- [Source Control Strategy](#source-control-strategy)
- [Success Criteria](#success-criteria)

---

## Executive Summary

### Scenario Description

This plan outlines the upgrade of the **PharmaCare** Windows Forms application from **.NET Framework 4.8** to **.NET 10.0 (Long Term Support)**. The application is a pharmacy management system featuring billing, medicine inventory, customer management, and integration with a MySQL database and external event APIs.

### Scope

**Project Affected:**
- PharmaCare.csproj (Windows Forms application, 6,189 LOC, 38 files)

**Current State:**
- Target Framework: .NET Framework 4.8
- Project Format: Legacy (non-SDK-style)
- NuGet Packages: 28 packages
- Database: MySQL (via MySql.Data 9.0.0)
- UI Technology: Windows Forms with System.Drawing

**Target State:**
- Target Framework: net10.0-windows
- Project Format: SDK-style
- NuGet Packages: 23 packages (5 removed as now in framework)
- Windows Desktop Support: Enabled
- Modern .NET runtime with improved performance and security

### Selected Strategy

**All-At-Once Strategy** - Single project upgraded in one atomic operation.

**Rationale:**
- Single standalone project with no project dependencies
- Clear, self-contained structure enables atomic upgrade
- Windows Forms compatibility verified for .NET 10.0
- All NuGet packages have compatible versions available
- No security vulnerabilities requiring immediate attention

### Complexity Assessment

**Discovered Metrics:**
- **Projects**: 1 (single Windows Forms application)
- **Dependency Depth**: 0 (no project dependencies)
- **API Issues**: 7,703 total
  - Binary Incompatible: 6,675 (primarily Windows Forms type references)
  - Source Incompatible: 1,023 (System.Drawing types)
  - Behavioral Changes: 5 (minimal runtime impact)
- **Package Issues**: 9 total
  - Upgrade Recommended: 4 packages
  - Framework-Included: 5 packages (to be removed)
- **Risk Level**: Medium (high API count but standard Windows Forms migration pattern)

**Classification: Medium Complexity**

The 7,703 API issues appear high but break down as:
- **89.3%** (6,879) are standard Windows Forms controls (Label, TextBox, Button, Panel, etc.)
- **10.5%** (809) are System.Drawing types (Font, Color, Graphics)
- **4.5%** (350) are legacy controls requiring modern alternatives

These are expected compatibility markers for Windows Forms migration and will be automatically resolved by:
1. Converting to SDK-style project with Windows Desktop support
2. Retargeting to net10.0-windows
3. Updating package references

The actual code changes required are minimal (configuration, using statements, legacy control replacements).

### Critical Issues

**No Blocking Issues Identified**

✅ **All packages compatible** with .NET 10.0 (no incompatible dependencies)  
✅ **No security vulnerabilities** in current package versions  
✅ **Windows Forms fully supported** in .NET 10.0  
✅ **MySQL driver compatible** (MySql.Data 9.0.0 supports .NET 10.0)  
✅ **No circular dependencies** or complex inter-project relationships

**Items Requiring Attention:**
- Legacy project format conversion to SDK-style
- Windows Desktop workload enablement (net10.0-windows)
- 4 packages need version updates for optimal compatibility
- 5 packages to be removed (now included in framework)
- System.Drawing.Common NuGet package reference (Windows-specific)

### Recommended Approach

**Atomic upgrade in single coordinated operation:**
1. Convert project to SDK-style format
2. Update target framework to net10.0-windows
3. Update/remove package references
4. Build and address any compilation errors
5. Test application functionality

**Iteration Strategy:** Fast batch (2-3 detail iterations)
- Iteration 2.x: Foundation (dependency analysis, strategy, stubs)
- Iteration 3.x: Complete project details and supporting sections
- Final: Source control and success criteria

**Estimated Timeline:** Single upgrade phase followed by validation

---

## Migration Strategy

### Approach Selection

**Selected: All-At-Once Strategy**

### Justification

The All-At-Once strategy is optimal for this upgrade because:

1. **Single Project**: Only one project exists, making coordinated atomic upgrade straightforward
2. **No Internal Dependencies**: No inter-project dependencies to manage or sequence
3. **Clean Structure**: Self-contained application with external-only dependencies
4. **Package Compatibility**: All required packages have .NET 10.0-compatible versions
5. **Standard Migration Pattern**: Windows Forms to .NET 10.0 is a well-established migration path

**Benefits:**
- ✅ Fastest completion time (single upgrade operation)
- ✅ No multi-targeting complexity
- ✅ No intermediate compatibility states to maintain
- ✅ Clean dependency resolution
- ✅ Single build/test cycle

**Risks:**
- ⚠️ Larger initial testing surface (entire application)
- ⚠️ All breaking changes must be addressed before application is functional

**Risk Mitigation:**
- Comprehensive breaking changes catalog (see [Breaking Changes Catalog](#breaking-changes-catalog))
- Detailed validation checklist
- Source control branch isolation (upgrade-to-NET10)

### All-At-Once Strategy Rationale

The All-At-Once strategy is specifically suited for this scenario because:

- **Small Solution Size**: 1 project falls well below the 30-project threshold for All-At-Once
- **Modern Framework**: Currently .NET Framework 4.8 (not .NET Framework 2.0-4.5.2 legacy)
- **Homogeneous Codebase**: Single application type (Windows Forms)
- **Low External Dependency Complexity**: All packages have clear .NET 10.0 versions
- **Assessment Validation**: Analysis confirms all packages compatible or upgradeable

### Dependency-Based Ordering

Not applicable for single-project solution. The upgrade sequence is linear:

1. **Prerequisites** (SDK, workload verification)
2. **Atomic Upgrade** (project conversion, framework update, package updates)
3. **Build Verification** (compilation, error resolution)
4. **Testing** (functional validation)

### Execution Approach

**Sequential Execution** (single project, no parallelization needed):

- Project file conversion to SDK-style
- Target framework update to net10.0-windows
- Package reference updates/removals
- Build and fix compilation errors
- Functional testing

All operations performed as a single coordinated batch in one upgrade task.

---

## Detailed Dependency Analysis

### Dependency Graph Summary

PharmaCare is a **single standalone project** with no project-to-project dependencies. The dependency structure is straightforward:

```
PharmaCare.csproj (net48)
├── External Dependencies
│   ├── .NET Framework 4.8 Base Class Library
│   ├── MySQL Database (via MySql.Data 9.0.0)
│   ├── Windows Forms Framework
│   ├── System.Drawing (GDI+)
│   └── 28 NuGet packages
└── No Project Dependencies
```

### Migration Grouping

Since there is only one project, there are no dependency-based migration phases. The project can be upgraded as a single atomic unit.

**Migration Phase:**
- **Phase 1 (Atomic Upgrade)**: PharmaCare.csproj

### External Dependencies

**Database Dependencies:**
- MySQL Server (version determined by connection string)
- MySql.Data 9.0.0 NuGet package (compatible with .NET 10.0)

**Platform Dependencies:**
- Windows Operating System (required for Windows Forms and System.Drawing)
- .NET 10.0 SDK (must be installed)
- Windows Desktop workload

**API Dependencies:**
- External HTTP API at `https://localhost:5001/api/events/ongoing` (referenced in `dashBoard.cs`)
- Newtonsoft.Json for API response deserialization

### Critical Path

There is no critical path analysis required since there is only one project. The upgrade follows a linear sequence:

1. Prerequisites verification (SDK installation)
2. Project file conversion
3. Package updates
4. Build verification
5. Functional testing

### Circular Dependencies

**None** - Single project structure has no circular dependency risks.

---

## Implementation Timeline

### Phase 0: Preparation

**Objective:** Verify environment readiness

**Operations:**
- Verify .NET 10.0 SDK installed (`dotnet --list-sdks`)
- Confirm Windows Desktop workload available
- Verify source control state (upgrade-to-NET10 branch active)

**Deliverables:**
- .NET 10.0 SDK confirmed installed
- Development environment ready

**Estimated Duration:** Minimal (verification only)

---

### Phase 1: Atomic Upgrade

**Objective:** Convert project and update all framework/package references in single coordinated operation

**Operations** (performed as single coordinated batch):

1. **Convert Project to SDK-Style**
   - Use automated conversion tool
   - Preserve configuration and resource files
   - Validate converted project structure

2. **Update Target Framework**
   - Set TargetFramework to net10.0-windows
   - Enable UseWindowsForms property
   - Configure output type (WinExe)

3. **Update Package References**
   - Remove 5 framework-included packages
   - Upgrade 4 packages to version 10.0.3
   - Add System.Drawing.Common package
   - Preserve 19 compatible packages

4. **Restore Dependencies**
   - Run `dotnet restore`
   - Verify no package conflicts

5. **Build Solution**
   - Compile project
   - Identify any compilation errors

6. **Fix Compilation Errors**
   - Address any designer file issues
   - Replace legacy controls if found
   - Verify using statements
   - Regenerate designer files if needed

7. **Rebuild and Verify**
   - Ensure 0 compilation errors
   - Review and address warnings

**Deliverables:**
- SDK-style project file
- Project targets net10.0-windows
- All packages updated/removed correctly
- Solution builds with 0 errors

**Estimated Duration:** Moderate (single session, some debugging expected)

---

### Phase 2: Test Validation

**Objective:** Verify application functionality matches .NET Framework version

**Operations:**

1. **Execute Functional Tests**
   - Test all user workflows
   - Verify database connectivity
   - Test API integration
   - Validate UI rendering

2. **Address Test Failures**
   - Debug any functional issues
   - Apply fixes as needed
   - Retest affected areas

3. **Performance Validation**
   - Compare startup time
   - Verify form rendering performance
   - Test with large datasets

**Deliverables:**
- All functional tests pass
- No performance regressions
- Application behaves identically to .NET Framework version

**Estimated Duration:** Moderate (comprehensive testing required)

---

### Timeline Visualization

```
Phase 0: Preparation
├─ SDK Verification [Minimal effort]
└─ Environment Check [Minimal effort]

Phase 1: Atomic Upgrade [Single session - Medium effort]
├─ Convert Project ───────────┐
├─ Update Framework ──────────┤
├─ Update Packages ───────────┤── Single
├─ Restore & Build ───────────┤   Coordinated
├─ Fix Compilation Errors ────┤   Operation
└─ Verify Build Success ──────┘

Phase 2: Testing [Medium effort]
├─ Functional Testing
├─ Performance Testing
└─ Regression Testing

✓ Complete - Ready for Production
```

---

### All-At-Once Strategy Timeline Considerations

**Single Upgrade Phase:**
- All project changes applied simultaneously
- No intermediate states to maintain
- Faster total completion time
- Higher short-term risk, mitigated by source control isolation

**Testing Phase:**
- More comprehensive than incremental (entire application)
- Single validation cycle
- Clear pass/fail criteria

**Total Timeline:** 2 phases (Preparation + Atomic Upgrade + Testing)

---

## Detailed Execution Steps

This section provides the exact sequence of operations for executing the All-At-Once upgrade strategy.

---

### Prerequisites Verification

**Step 0.1: Verify .NET 10.0 SDK**

```bash
dotnet --list-sdks
```

**Expected Output:** Should include `.NET 10.0.x`

**If Not Installed:**
- Download from: https://dotnet.microsoft.com/download/dotnet/10.0
- Install .NET 10.0 SDK
- Restart terminal/IDE
- Re-verify

**Step 0.2: Verify Windows Desktop Workload**

In Visual Studio:
- Tools → Get Tools and Features
- Verify ".NET desktop development" workload installed
- If not, install and restart Visual Studio

**Step 0.3: Confirm Branch State**

```bash
git status
git branch
```

**Expected:** On `upgrade-to-NET10` branch with clean working directory

---

### Step 1: Convert Project to SDK-Style

**Operation:** Convert PharmaCare.csproj from legacy format to SDK-style

**Execution:**
- Use `upgrade_convert_project_to_sdk_style` tool
- Automated conversion handles:
  - Simplifying project XML structure
  - Converting packages.config to PackageReference format
  - Removing explicit file listings (uses implicit inclusion)
  - Preserving configuration files (App.config)

**Manual Verification After Conversion:**
1. Open PharmaCare.csproj in text editor
2. Verify first line: `<Project Sdk="Microsoft.NET.Sdk">`
3. Verify simplified structure (no long file lists)
4. Verify PackageReference elements present

**Expected Result:** Clean SDK-style project file

**Rollback If Needed:** Git checkout to restore original

---

### Step 2: Update Target Framework and Windows Forms Support

**Operation:** Modify PharmaCare.csproj PropertyGroup

**Current:**
```xml
<PropertyGroup>
  <TargetFramework>net48</TargetFramework>
  <OutputType>WinExe</OutputType>
  <!-- other properties -->
</PropertyGroup>
```

**Update To:**
```xml
<PropertyGroup>
  <OutputType>WinExe</OutputType>
  <TargetFramework>net10.0-windows</TargetFramework>
  <UseWindowsForms>true</UseWindowsForms>
  <Nullable>enable</Nullable>
  <!-- preserve other properties like AssemblyName, RootNamespace, etc. -->
</PropertyGroup>
```

**Key Changes:**
- `TargetFramework`: `net48` → `net10.0-windows`
- `UseWindowsForms`: `true` (add if not present)
- `Nullable`: `enable` (optional but recommended for modern C#)

**Verification:**
```bash
dotnet build PharmaCare.csproj --no-restore
```

Expected: Error about missing packages (not restored yet) but confirms TFM recognized

---

### Step 3: Update Package References

**Reference the complete package matrix in [Package Update Reference](#package-update-reference)**

**Step 3.1: Remove Framework-Included Packages**

Delete these `<PackageReference>` elements:
```xml
<PackageReference Include="System.Buffers" Version="4.6.1" />
<PackageReference Include="System.Memory" Version="4.6.3" />
<PackageReference Include="System.Numerics.Vectors" Version="4.6.1" />
<PackageReference Include="System.Threading.Tasks.Extensions" Version="4.6.3" />
<PackageReference Include="System.ValueTuple" Version="4.6.1" />
```

**Step 3.2: Upgrade Package Versions**

Update `Version` attributes:
```xml
<!-- Before → After -->
<PackageReference Include="Microsoft.Bcl.TimeProvider" Version="8.0.1" />
<!-- Change to: -->
<PackageReference Include="Microsoft.Bcl.TimeProvider" Version="10.0.3" />

<PackageReference Include="Microsoft.Extensions.Logging.Abstractions" Version="2.1.0" />
<!-- Change to: -->
<PackageReference Include="Microsoft.Extensions.Logging.Abstractions" Version="10.0.3" />

<PackageReference Include="System.Configuration.ConfigurationManager" Version="8.0.0" />
<!-- Change to: -->
<PackageReference Include="System.Configuration.ConfigurationManager" Version="10.0.3" />

<PackageReference Include="System.Diagnostics.DiagnosticSource" Version="8.0.1" />
<!-- Change to: -->
<PackageReference Include="System.Diagnostics.DiagnosticSource" Version="10.0.3" />
```

**Step 3.3: Add System.Drawing.Common**

Add new PackageReference:
```xml
<PackageReference Include="System.Drawing.Common" Version="10.0.3" />
```

**Step 3.4: Verify Unchanged Packages**

Ensure these remain as-is (19 packages):
- BouncyCastle.Cryptography 2.3.1
- MySql.Data 9.0.0
- All Microsoft.IdentityModel.* packages
- K4os compression packages
- System.Text.Json, System.IO.Pipelines, etc.

---

### Step 4: Restore Dependencies

**Operation:** Restore NuGet packages

```bash
cd E:\.Net\PharmaCare
dotnet restore PharmaCare.csproj
```

**Expected Output:**
- All packages restored successfully
- No version conflicts
- No warnings about incompatible packages

**If Errors Occur:**
- Check package versions match specification
- Verify no typos in package names
- Confirm .NET 10.0 SDK is active (`dotnet --version`)

---

### Step 5: Build Solution

**Operation:** Compile project to identify errors

```bash
dotnet build PharmaCare.csproj
```

**Expected Scenarios:**

**Scenario A - Clean Build (Ideal):**
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```
→ Proceed to Step 7 (Testing)

**Scenario B - Warnings Only:**
```
Build succeeded.
    X Warning(s)
    0 Error(s)
```
→ Review warnings, document, proceed to Step 7

**Scenario C - Compilation Errors:**
```
Build FAILED.
    X Warning(s)
    Y Error(s)
```
→ Proceed to Step 6 (Fix Errors)

---

### Step 6: Fix Compilation Errors

**Reference [Breaking Changes Catalog](#breaking-changes-catalog) for resolution guidance**

**Common Error Patterns and Fixes:**

**Error Pattern 1: Designer File Issues**
```
Error CS0103: The name 'label1' does not exist in the current context
```

**Fix:**
1. Open affected form in Visual Studio Designer (double-click .cs file, View Designer)
2. Save the form (Ctrl+S) to regenerate .Designer.cs
3. Rebuild

**Error Pattern 2: Legacy Control Not Found**
```
Error CS0246: The type or namespace name 'StatusBar' could not be found
```

**Fix:**
1. Open form in Designer
2. Delete legacy control (StatusBar, MainMenu, ToolBar, etc.)
3. Add modern equivalent (StatusStrip, MenuStrip, ToolStrip)
4. Reconfigure properties and events
5. Update code-behind references to new control

**Error Pattern 3: Missing Using Statement**
```
Error CS0246: The type or namespace name 'Font' could not be found
```

**Fix:**
Add to top of file:
```csharp
using System.Drawing;
```

**Error Pattern 4: Configuration Manager Not Found**
```
Error CS0103: The name 'ConfigurationManager' does not exist
```

**Fix:**
Verify System.Configuration.ConfigurationManager package added, then:
```csharp
using System.Configuration;
```

**Error Pattern 5: Nullable Reference Warning**
```
Warning CS8600: Converting null literal or possible null value to non-nullable type
```

**Fix (Optional):**
- Add null-forgiving operator: `variable!`
- Or add null check: `if (variable != null)`
- Or set `<Nullable>disable</Nullable>` in project file if too many warnings

**Iterative Error Resolution:**
1. Build to get error list
2. Fix highest-priority errors (syntax, missing types)
3. Rebuild
4. Repeat until 0 errors

---

### Step 7: Rebuild and Verify

**Operation:** Final build verification

```bash
dotnet clean PharmaCare.csproj
dotnet build PharmaCare.csproj
```

**Success Criteria:**
- ✅ Build succeeded
- ✅ 0 Errors
- ✅ Warnings reviewed and understood (or 0 warnings)

**Verification Checklist:**
- [ ] Project builds without errors
- [ ] Output directory contains PharmaCare.exe
- [ ] All dependencies resolved (check bin/Debug/net10.0-windows/)
- [ ] No missing assembly errors

---

### Post-Build Validation

**Step 8: Launch Application**

```bash
cd E:\.Net\PharmaCare\bin\Debug\net10.0-windows
.\PharmaCare.exe
```

**Or in Visual Studio:** Press F5 (Debug) or Ctrl+F5 (Run without Debug)

**Initial Validation:**
- [ ] Application launches without crash
- [ ] Main form renders correctly
- [ ] No immediate exceptions

**If Application Crashes on Startup:**
1. Check debug output for exceptions
2. Verify App.config copied to output directory
3. Check connection string validity
4. Review any initialization code in Program.cs or main form constructor

---

### Step 9: Functional Testing

**See [Testing & Validation Strategy](#testing--validation-strategy) for comprehensive test plan**

**Quick Smoke Tests:**

1. **Authentication:**
   - Launch application
   - Log in with test credentials
   - Verify role-based UI (admin buttons visible/hidden correctly)

2. **Database Connectivity:**
   - Perform action that queries database (e.g., search medicine)
   - Verify data loads

3. **Medicine Search:**
   - Type in search box
   - Verify autocomplete works
   - Select medicine
   - Verify details populate (price, stock, dates)

4. **Billing Operation:**
   - Add item to bill
   - Verify calculations
   - Create bill
   - Verify database updated

5. **UI Rendering:**
   - Check all forms load correctly
   - Verify fonts, colors, layouts match original
   - Test DataGridView display

**If Any Test Fails:**
- Note specific failure
- Check for error messages
- Review related code area
- Apply fix
- Rebuild and retest

---

### Completion Criteria

**Upgrade is complete when:**
- [x] All prerequisite steps completed
- [x] Project converted to SDK-style
- [x] Target framework updated to net10.0-windows
- [x] All package references updated/removed correctly
- [x] Project builds with 0 errors
- [x] Application launches successfully
- [x] All functional tests pass
- [x] No behavioral regressions detected
- [x] Performance acceptable

**Next Step:** Commit changes and prepare for merge (see [Source Control Strategy](#source-control-strategy))

---

## Project-by-Project Migration Plans

### Project: PharmaCare.csproj

**Current State:**
- Target Framework: net48 (.NET Framework 4.8)
- Project Format: Legacy (non-SDK-style)
- Project Type: Windows Forms Application
- Lines of Code: 6,189
- Code Files: 27
- Total Files: 38
- Dependencies: 0 project dependencies, 28 NuGet packages

**Target State:**
- Target Framework: net10.0-windows
- Project Format: SDK-style
- NuGet Packages: 23 (5 removed, 4 upgraded, 19 unchanged)
- Windows Desktop Support: Enabled

---

#### Migration Steps

##### 1. Prerequisites

**Verify .NET 10.0 SDK Installation:**
- Confirm .NET 10.0 SDK is installed on development machine
- Verify Windows Desktop workload is available
- Command to check: `dotnet --list-sdks`

**Expected outcome**: .NET 10.0 SDK listed in output

##### 2. Project File Conversion to SDK-Style

**Current Legacy Format:**
The existing PharmaCare.csproj uses the legacy .NET Framework format with:
- Verbose MSBuild syntax
- Explicit file listings
- Packages.config for NuGet references
- App.config for configuration

**Target SDK-Style Format:**
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <!-- Updated package references -->
  </ItemGroup>
</Project>
```

**Conversion Process:**
1. **Automated Conversion**: Use upgrade_convert_project_to_sdk_style tool
2. **Manual Review**: Verify converted project structure
3. **Preserve Configuration**: Ensure App.config settings migrated appropriately

**Expected outcome**: Clean SDK-style project file with implicit file inclusion

##### 3. Target Framework Update

**Change:**
```xml
<!-- Before -->
<TargetFramework>net48</TargetFramework>

<!-- After -->
<TargetFramework>net10.0-windows</TargetFramework>
<UseWindowsForms>true</UseWindowsForms>
```

**Rationale:**
- `net10.0-windows`: Windows-specific TFM required for Windows Forms
- `UseWindowsForms`: Explicitly enables Windows Forms support
- Ensures access to Windows Desktop APIs

**Expected outcome**: Project targets .NET 10.0 with Windows Forms support

##### 4. Package Reference Updates

See [Package Update Reference](#package-update-reference) for complete matrix.

**Summary of Changes:**

**Packages to Remove** (now included in .NET 10.0 framework):
- System.Buffers 4.6.1
- System.Memory 4.6.3
- System.Numerics.Vectors 4.6.1
- System.Threading.Tasks.Extensions 4.6.3
- System.ValueTuple 4.6.1

**Packages to Upgrade:**
- Microsoft.Bcl.TimeProvider: 8.0.1 → 10.0.3
- Microsoft.Extensions.Logging.Abstractions: 2.1.0 → 10.0.3
- System.Configuration.ConfigurationManager: 8.0.0 → 10.0.3
- System.Diagnostics.DiagnosticSource: 8.0.1 → 10.0.3

**Packages to Add:**
- System.Drawing.Common (if not automatically included) - Required for System.Drawing on .NET 10.0

**Packages Unchanged** (19 packages):
- BouncyCastle.Cryptography 2.3.1
- Google.Protobuf 3.26.1
- K4os.Compression.LZ4 1.3.8
- K4os.Compression.LZ4.Streams 1.3.8
- K4os.Hash.xxHash 1.0.8
- Microsoft.Bcl.AsyncInterfaces 10.0.3
- Microsoft.IdentityModel.* (8.16.0 series)
- MySql.Data 9.0.0
- Newtonsoft.Json (if present)
- System.* (various compatible packages)

**Expected outcome**: Package references updated to .NET 10.0-compatible versions

##### 5. Expected Breaking Changes

See [Breaking Changes Catalog](#breaking-changes-catalog) for comprehensive list.

**High-Probability Breaking Changes:**

**Windows Forms:**
- Most API issues (6,675) are Windows Forms type references that resolve automatically with net10.0-windows
- Legacy controls (StatusBar, MainMenu, ContextMenu, ToolBar) if used must be replaced with modern equivalents:
  - StatusBar → StatusStrip
  - MainMenu/MenuItem → MenuStrip/ToolStripMenuItem
  - ContextMenu → ContextMenuStrip
  - ToolBar → ToolStrip

**System.Drawing:**
- 1,023 source incompatible issues in System.Drawing namespace
- Resolution: Add System.Drawing.Common NuGet package reference
- No code changes required; package provides compatibility layer

**Configuration System:**
- App.config → Supported via System.Configuration.ConfigurationManager package (already upgrading)
- Connection strings and app settings should continue working

**API/Integration:**
- HttpClient usage in LoadOngoingEvent() method should work unchanged
- Newtonsoft.Json deserialization compatible

**Expected outcome**: Compilation errors identified and categorized

##### 6. Code Modifications

**App.config Handling:**
- App.config supported in .NET 10.0 Windows apps via System.Configuration.ConfigurationManager
- No migration to appsettings.json required (optional improvement)
- Verify connection strings load correctly

**Using Statements:**
- May need to add: `using System.Drawing;` if not already present
- Existing using statements should remain valid

**Legacy Controls Replacement** (if present in project):
```csharp
// If project uses these legacy controls (check .Designer.cs files):
// StatusBar → StatusStrip
// MainMenu → MenuStrip
// MenuItem → ToolStripMenuItem
// ContextMenu → ContextMenuStrip
// ToolBar → ToolStrip
```

**Designer Files:**
- Auto-generated .Designer.cs files may need regeneration if Visual Studio flags issues
- Right-click form → "View Designer" → Save to regenerate

**Platform-Specific Code:**
- P/Invoke declarations (SendMessage, ReleaseCapture in dashBoard.cs) should work unchanged
- Windows-specific APIs fully supported in net10.0-windows

**Expected outcome**: Code compiles without errors

##### 7. Testing Strategy

**Unit Testing:**
- No test projects identified in assessment
- Manual functional testing required

**Integration Testing:**
- **Database Connectivity**: Verify MySQL connection and queries
  - Test DatabaseHelper.GetConnection()
  - Verify parameterized queries execute correctly
  - Check transaction handling in createBillBtn_Click

- **API Integration**: Test LoadOngoingEvent() method
  - Verify HttpClient connectivity to event API
  - Test JSON deserialization with Newtonsoft.Json

- **Windows Forms Functionality**:
  - Form loading and initialization
  - User authentication and role-based access
  - Medicine search and autocomplete
  - Billing operations and calculations
  - DataGridView population and manipulation
  - Timer functionality (Nepali time display)

**Performance Testing:**
- Application startup time
- Form rendering performance
- Database query performance
- Large dataset handling (DataGridView)

**Regression Testing:**
- Complete user workflow testing:
  1. Login functionality
  2. Medicine search and selection
  3. Bill creation and saving
  4. Inventory management (if accessible)
  5. Admin functions (if accessible)
  6. Customer management
  7. Earning calculations

**Expected outcome**: All functional tests pass; application behavior matches .NET Framework version

##### 8. Validation Checklist

- [ ] .NET 10.0 SDK installed and verified
- [ ] Project converted to SDK-style format
- [ ] Target framework set to net10.0-windows
- [ ] UseWindowsForms property enabled
- [ ] All package references updated/removed as specified
- [ ] Project builds without errors
- [ ] Project builds without warnings (or warnings understood and documented)
- [ ] Application launches successfully
- [ ] Forms load and render correctly
- [ ] Database connectivity works (MySQL)
- [ ] API integration works (event loading)
- [ ] User authentication functions
- [ ] Medicine search and autocomplete operational
- [ ] Billing operations complete successfully
- [ ] DataGridView displays data correctly
- [ ] Timer updates display as expected
- [ ] No security vulnerabilities introduced
- [ ] No performance regressions observed
- [ ] All user workflows tested and functional

**Expected outcome**: All checklist items verified ✓

---

## Package Update Reference

### Package Update Summary

| Category | Count | Action |
|----------|-------|--------|
| **Remove** (included in framework) | 5 | Delete PackageReference |
| **Upgrade** (new version recommended) | 4 | Update Version attribute |
| **Unchanged** (already compatible) | 19 | No action required |
| **Add** (new requirement) | 1 | Add PackageReference for System.Drawing.Common |
| **Total Packages** | **28 → 24** | Net change: -4 packages |

---

### Packages to Remove

These packages are now included in the .NET 10.0 framework and should be removed:

| Package | Current Version | Reason | Projects Affected |
|---------|----------------|--------|-------------------|
| System.Buffers | 4.6.1 | Included in .NET 10.0 BCL | PharmaCare.csproj |
| System.Memory | 4.6.3 | Included in .NET 10.0 BCL | PharmaCare.csproj |
| System.Numerics.Vectors | 4.6.1 | Included in .NET 10.0 BCL | PharmaCare.csproj |
| System.Threading.Tasks.Extensions | 4.6.3 | Included in .NET 10.0 BCL | PharmaCare.csproj |
| System.ValueTuple | 4.6.1 | Included in .NET 10.0 BCL | PharmaCare.csproj |

**Action:** Remove `<PackageReference>` elements from project file

---

### Packages to Upgrade

These packages should be updated to newer versions for optimal .NET 10.0 compatibility:

| Package | Current | Target | Projects | Update Reason |
|---------|---------|--------|----------|---------------|
| Microsoft.Bcl.TimeProvider | 8.0.1 | 10.0.3 | PharmaCare.csproj | Framework version alignment |
| Microsoft.Extensions.Logging.Abstractions | 2.1.0 | 10.0.3 | PharmaCare.csproj | Major version update for .NET 10.0 APIs |
| System.Configuration.ConfigurationManager | 8.0.0 | 10.0.3 | PharmaCare.csproj | Framework version alignment |
| System.Diagnostics.DiagnosticSource | 8.0.1 | 10.0.3 | PharmaCare.csproj | Framework version alignment |

**Action:** Update `Version` attribute in `<PackageReference>` elements

**Expected Breaking Changes:**
- **Microsoft.Extensions.Logging.Abstractions 2.1.0 → 10.0.3**: Major version jump; ILogger interface compatible, but check for deprecated APIs if using advanced features
- **Other packages**: Minor updates, no breaking changes expected (framework alignment)

---

### Packages to Add

New package requirements for .NET 10.0:

| Package | Version | Reason | Projects |
|---------|---------|--------|----------|
| System.Drawing.Common | 10.0.3 | Required for System.Drawing APIs on .NET 10.0 | PharmaCare.csproj |

**Action:** Add `<PackageReference Include="System.Drawing.Common" Version="10.0.3" />` if not automatically included

**Note:** System.Drawing.Common is Windows-specific and supported for Windows desktop applications. For cross-platform scenarios, consider alternatives like SkiaSharp or ImageSharp, but for Windows Forms on Windows, System.Drawing.Common is the recommended approach.

---

### Packages Unchanged (Compatible)

These packages are already compatible with .NET 10.0 and require no changes:

#### Cryptography & Security
| Package | Version | Status |
|---------|---------|--------|
| BouncyCastle.Cryptography | 2.3.1 | ✅ Compatible |
| Microsoft.IdentityModel.Abstractions | 8.16.0 | ✅ Compatible |
| Microsoft.IdentityModel.JsonWebTokens | 8.16.0 | ✅ Compatible |
| Microsoft.IdentityModel.Logging | 8.16.0 | ✅ Compatible |
| Microsoft.IdentityModel.Tokens | 8.16.0 | ✅ Compatible |
| System.IdentityModel.Tokens.Jwt | 8.16.0 | ✅ Compatible |

#### Database & Data
| Package | Version | Status |
|---------|---------|--------|
| MySql.Data | 9.0.0 | ✅ Compatible - Fully supports .NET 10.0 |
| Google.Protobuf | 3.26.1 | ✅ Compatible |

#### Compression
| Package | Version | Status |
|---------|---------|--------|
| K4os.Compression.LZ4 | 1.3.8 | ✅ Compatible |
| K4os.Compression.LZ4.Streams | 1.3.8 | ✅ Compatible |
| K4os.Hash.xxHash | 1.0.8 | ✅ Compatible |
| ZstdSharp.Port | 0.8.0 | ✅ Compatible |

#### Core Extensions
| Package | Version | Status |
|---------|---------|--------|
| Microsoft.Bcl.AsyncInterfaces | 10.0.3 | ✅ Compatible |
| System.Runtime.CompilerServices.Unsafe | 6.1.2 | ✅ Compatible |
| System.IO.Pipelines | 10.0.3 | ✅ Compatible |

#### Serialization & HTTP
| Package | Version | Status |
|---------|---------|--------|
| System.Net.Http.Json | 10.0.3 | ✅ Compatible |
| System.Text.Encodings.Web | 10.0.3 | ✅ Compatible |
| System.Text.Json | 10.0.3 | ✅ Compatible |

#### Other
| Package | Version | Status |
|---------|---------|--------|
| NuGet.Frameworks | 6.11.0 | ✅ Compatible |

**Note:** Newtonsoft.Json is not listed in the assessment but appears to be used in dashBoard.cs (`Newtonsoft.Json.JsonConvert`). If present, it is compatible with .NET 10.0 and requires no changes.

---

### Package Update Implementation

**Before (Legacy format in packages.config):**
```xml
<package id="System.Memory" version="4.6.3" targetFramework="net48" />
<package id="Microsoft.Extensions.Logging.Abstractions" version="2.1.0" targetFramework="net48" />
```

**After (SDK-style format in .csproj):**
```xml
<ItemGroup>
  <!-- Removed: System.Memory, System.Buffers, etc. (now in framework) -->

  <!-- Upgraded packages -->
  <PackageReference Include="Microsoft.Bcl.TimeProvider" Version="10.0.3" />
  <PackageReference Include="Microsoft.Extensions.Logging.Abstractions" Version="10.0.3" />
  <PackageReference Include="System.Configuration.ConfigurationManager" Version="10.0.3" />
  <PackageReference Include="System.Diagnostics.DiagnosticSource" Version="10.0.3" />

  <!-- Added for .NET 10.0 -->
  <PackageReference Include="System.Drawing.Common" Version="10.0.3" />

  <!-- Unchanged packages -->
  <PackageReference Include="MySql.Data" Version="9.0.0" />
  <PackageReference Include="BouncyCastle.Cryptography" Version="2.3.1" />
  <!-- ... other unchanged packages ... -->
</ItemGroup>
```

---

### Package Restore

After updating package references:

```bash
dotnet restore PharmaCare.csproj
```

**Expected outcome:** All packages restored successfully with no conflicts

---

## Breaking Changes Catalog

### Overview of Breaking Changes

The assessment identified 7,703 API compatibility issues. However, the majority (89.3%) are **Windows Forms type references** that resolve automatically when the project is configured correctly for .NET 10.0. The actual code-level breaking changes requiring manual intervention are minimal.

---

### Category 1: Windows Forms Type References (6,675 issues - 86.7%)

**Nature:** Binary incompatible - These are type references that change between .NET Framework and .NET 10.0

**Resolution:** **Automatic** - No code changes required

These issues resolve when:
1. Project targets `net10.0-windows`
2. `<UseWindowsForms>true</UseWindowsForms>` is set in project file
3. Project references the correct Windows Forms assemblies

**Most Frequent Types:**
- System.Windows.Forms.Label (1,142 references)
- System.Windows.Forms.TextBox (578 references)
- System.Windows.Forms.Panel (421 references)
- System.Windows.Forms.Button (375 references)
- System.Windows.Forms.Control properties and methods (1,000+ references)
- System.Windows.Forms.DataGridView (87 references)
- System.Windows.Forms.MessageBox, DialogResult, etc.

**Action Required:** None - Framework change resolves these automatically

---

### Category 2: System.Drawing Type References (1,023 issues - 13.3%)

**Nature:** Source incompatible - Requires NuGet package reference

**Resolution:** **Add Package Reference**

System.Drawing namespace moved to NuGet package `System.Drawing.Common` in .NET Core/.NET 5+.

**Affected Types:**
- System.Drawing.Font (160 references)
- System.Drawing.FontStyle (160 references)
- System.Drawing.GraphicsUnit (152 references)
- System.Drawing.Color (110+ references)
- System.Drawing.Image (27 references)
- System.Drawing.ContentAlignment (39 references)

**Action Required:**
```xml
<PackageReference Include="System.Drawing.Common" Version="10.0.3" />
```

**Code Changes:** None - Adding package provides type resolution

**Files Affected:** 
- All .Designer.cs files (auto-generated)
- dashBoard.cs (Color usage: `Color.FromArgb`, `Color.Gray`, `Color.Black`)
- Any other files using Font, Color, Graphics

---

### Category 3: Legacy Windows Forms Controls (350 issues - 4.5%)

**Nature:** Controls removed from .NET Core/.NET 5+ with modern replacements

**Resolution:** **Replace with Modern Equivalents** (if used)

**Check project for these legacy controls:**

| Legacy Control | Modern Replacement | Migration Notes |
|----------------|-------------------|-----------------|
| StatusBar | StatusStrip | Similar API, improved theming |
| MainMenu | MenuStrip | Compatible structure, better rendering |
| MenuItem | ToolStripMenuItem | Used within MenuStrip |
| ContextMenu | ContextMenuStrip | Right-click menu equivalent |
| ToolBar | ToolStrip | Modern toolbar with better customization |
| DataGrid | DataGridView | Already using DataGridView ✓ |

**Assessment of PharmaCare.csproj:**
- **DataGridView**: Already in use (modern control) ✓
- **Legacy controls**: Not evident in dashBoard.cs sample
- **Action**: Check all .Designer.cs files for StatusBar, MainMenu, ContextMenu, MenuItem, ToolBar

**If Legacy Controls Found:**
1. Open affected form in Visual Studio Designer
2. Delete legacy control
3. Add modern replacement from toolbox
4. Reconfigure properties and event handlers
5. Update code-behind references

**Estimated Effort:** Low to Medium (depends on number of legacy controls, likely none based on sample)

---

### Category 4: Configuration System (2 issues - 0.03%)

**Nature:** Legacy app.config/web.config system

**Resolution:** **Use Compatibility Package** (already in upgrade plan)

**Package:** System.Configuration.ConfigurationManager (upgrading 8.0.0 → 10.0.3)

**Impact:**
- App.config continues to work
- ConfigurationManager.ConnectionStrings and AppSettings accessible
- No migration to appsettings.json required

**Code Pattern (works unchanged):**
```csharp
string connectionString = ConfigurationManager.ConnectionStrings["MyDB"].ConnectionString;
string setting = ConfigurationManager.AppSettings["MySetting"];
```

**Action Required:** None - Package upgrade maintains compatibility

---

### Category 5: IdentityModel & Claims (8 issues - 0.1%)

**Nature:** Windows Identity Foundation APIs

**Resolution:** **Use Modern Identity Packages** (already in project)

**Packages Already Present:**
- Microsoft.IdentityModel.Abstractions 8.16.0 ✓
- Microsoft.IdentityModel.JsonWebTokens 8.16.0 ✓
- Microsoft.IdentityModel.Logging 8.16.0 ✓
- Microsoft.IdentityModel.Tokens 8.16.0 ✓
- System.IdentityModel.Tokens.Jwt 8.16.0 ✓

**Action Required:** None - Modern packages already in use, compatible with .NET 10.0

---

### Category 6: Behavioral Changes (5 issues - 0.06%)

**Nature:** Runtime behavior changes between .NET Framework and .NET 10.0

**Resolution:** **Testing and Validation**

**Potential Behavioral Changes:**

1. **DateTime Parsing**: More strict in .NET Core/10.0
   - **Impact**: Low (PharmaCare uses specific formats)
   - **Action**: Test date parsing in Timer_Tick method

2. **String Comparison**: Culture-specific behavior differences
   - **Impact**: Low (uses case-insensitive comparisons)
   - **Action**: Test medicine search functionality

3. **Threading/Tasks**: Improved async/await behavior
   - **Impact**: Low (LoadOngoingEvent uses async correctly)
   - **Action**: Test async operations

4. **Decimal Parsing**: NumberStyles behavior
   - **Impact**: Low (uses specific formats)
   - **Action**: Test GetTotalAmount() and currency parsing

5. **Database Parameter Handling**: MySql.Data behavioral differences
   - **Impact**: Low (uses parameterized queries correctly)
   - **Action**: Test all database operations

**Action Required:** Comprehensive functional testing (covered in Testing Strategy)

---

### Breaking Changes by File/Area

**Auto-Generated Designer Files (.Designer.cs):**
- **Impact**: High count of type references, low actual impact
- **Resolution**: May regenerate automatically; if errors, regenerate by opening in Designer
- **Action**: Build and verify; regenerate if needed

**dashBoard.cs:**
- **Color Usage**: Requires System.Drawing.Common package
- **Windows Forms Controls**: All modern controls, no legacy replacements needed
- **P/Invoke (SendMessage, ReleaseCapture)**: Fully supported, no changes
- **HttpClient/Async**: Compatible, no changes
- **MySQL Database Access**: MySql.Data 9.0.0 supports .NET 10.0, no changes
- **Newtonsoft.Json**: Compatible, no changes

**App.config:**
- **Connection Strings**: Supported via System.Configuration.ConfigurationManager
- **App Settings**: Supported via System.Configuration.ConfigurationManager
- **Action**: No migration required

**Other .cs Files:**
- Similar patterns expected (Windows Forms, database, business logic)
- No breaking changes anticipated beyond System.Drawing.Common package requirement

---

### Breaking Changes Summary Table

| Category | Issue Count | Actual Breaking Changes | Code Changes Required | Resolution Complexity |
|----------|-------------|------------------------|----------------------|----------------------|
| Windows Forms Types | 6,675 | 0 | None | Low (automatic) |
| System.Drawing Types | 1,023 | 1 (package) | None | Low (add package) |
| Legacy Controls | 350 | 0-10 (verify) | 0-10 controls | Low-Medium (if present) |
| Configuration | 2 | 0 | None | Low (package handles) |
| Identity APIs | 8 | 0 | None | Low (modern packages) |
| Behavioral Changes | 5 | 5 | Testing only | Low (validation) |
| **Total** | **7,703** | **6-16** | **0-10** | **Low overall** |

---

### Recommended Breaking Change Resolution Order

1. **Phase 1 - Project Setup** (resolves 6,675 issues automatically):
   - Convert to SDK-style
   - Set TargetFramework to net10.0-windows
   - Enable UseWindowsForms

2. **Phase 2 - Package Management** (resolves 1,023 issues):
   - Add System.Drawing.Common package
   - Remove framework-included packages
   - Upgrade 4 packages

3. **Phase 3 - Build & Fix** (resolves 0-10 issues):
   - Build project
   - Check for legacy control errors
   - Replace legacy controls if found

4. **Phase 4 - Behavioral Testing** (validates 5 behavioral changes):
   - Test date/time handling
   - Test string comparisons
   - Test async operations
   - Test decimal/currency parsing
   - Test database operations

**Expected Total Manual Changes:** 0-10 control replacements (likely 0 based on modern DataGridView usage)

---

## Risk Management

### High-Risk Changes

| Project | Risk Level | Description | Mitigation |
|---------|-----------|-------------|------------|
| PharmaCare.csproj | Medium | 7,703 API compatibility issues primarily in Windows Forms and System.Drawing | Most issues are type references that auto-resolve with SDK-style + net10.0-windows; actual code changes minimal |
| PharmaCare.csproj | Low | Legacy project format conversion | Use automated converter; SDK-style format is simpler and well-tested |
| PharmaCare.csproj | Low | 4 package upgrades required | All packages have stable .NET 10.0 versions; upgrade is straightforward |
| PharmaCare.csproj | Low | 5 packages to remove (now in framework) | Clean removal; functionality built into .NET 10.0 |

### All-At-Once Strategy Risk Factors

**Higher Initial Risk:**
- All changes applied simultaneously
- Entire application must compile and run after upgrade
- No partial fallback state

**Mitigation Strategies:**
1. **Source Control Isolation**: Dedicated upgrade branch (upgrade-to-NET10) with main branch unchanged
2. **Comprehensive Testing**: Full application testing before merge
3. **Breaking Changes Catalog**: Pre-identified breaking changes with resolutions
4. **Rollback Plan**: Can abandon branch and retry if needed

### Security Vulnerabilities

**Status: None Identified**

The assessment found **no security vulnerabilities** in the current NuGet package versions. All packages are either:
- Already at secure versions
- Being upgraded to latest stable versions
- Being removed (functionality in framework)

### Contingency Plans

**Scenario: Project Conversion Fails**
- **Alternative**: Manual SDK-style project creation, copy source files
- **Effort**: Low (single project, standard structure)

**Scenario: Windows Forms Compatibility Issues**
- **Alternative**: Verify Windows Desktop workload installed, use net10.0-windows TFM
- **Effort**: Low (installation/configuration)
- **Reference**: https://docs.microsoft.com/dotnet/desktop/winforms/

**Scenario: System.Drawing Issues**
- **Alternative**: Add System.Drawing.Common NuGet package (Windows-specific)
- **Effort**: Low (single package reference)
- **Note**: System.Drawing.Common is supported on Windows in .NET 10.0

**Scenario: MySQL Driver Compatibility**
- **Alternative**: MySql.Data 9.0.0 supports .NET 10.0; if issues arise, consider MySqlConnector (alternative driver)
- **Effort**: Low to Medium (driver API is mostly compatible)

**Scenario: Breaking Changes in Package Updates**
- **Alternative**: Check package release notes, adjust code to new APIs
- **Effort**: Low to Medium (4 packages upgrading, all are Microsoft packages with good documentation)

**Scenario: Compilation Errors After Upgrade**
- **Expected**: Some errors likely in auto-generated designer files or legacy control usage
- **Resolution**: Follow Breaking Changes Catalog, update designer code if needed
- **Effort**: Low to Medium (standard Windows Forms migration issues)

### Rollback Procedures

**If Upgrade Must Be Aborted:**

1. **Discard Changes**: 
   ```bash
   git checkout main
   git branch -D upgrade-to-NET10
   ```

2. **Restart Upgrade**:
   - Create new upgrade branch
   - Analyze lessons learned
   - Adjust approach if needed

3. **Partial Rollback** (if needed):
   - Committed checkpoints available throughout upgrade
   - Can reset to specific commit within upgrade branch
   - Preserve working changes, discard problematic ones

**Source Control Safety Net:**
- Main branch remains untouched
- All changes in isolated upgrade-to-NET10 branch
- Can abandon and retry without impact

---

## Testing & Validation Strategy

### Testing Approach

**No Automated Tests Identified** in the assessment. All testing will be **manual functional testing** to verify application behavior matches the .NET Framework 4.8 version.

---

### Phase-by-Phase Testing Requirements

#### Phase 0: Preparation Testing
**Not Applicable** - Prerequisites verification only

#### Phase 1: Atomic Upgrade Testing

**Build Verification** (performed during upgrade):
- [ ] Project builds without errors
- [ ] No package restore conflicts
- [ ] Output executable generated

**Immediate Post-Build Tests:**
- [ ] Application launches without crash
- [ ] Main window displays
- [ ] No startup exceptions

#### Phase 2: Comprehensive Functional Testing

**Full application validation** - See detailed test cases below

---

### Comprehensive Validation Test Cases

#### Test Suite 1: Authentication & User Management

**Test 1.1: User Login**
- [ ] Launch application
- [ ] Enter valid credentials
- [ ] Verify successful login
- [ ] Verify greeting displays: "Hi {fullName}!"

**Test 1.2: Role-Based Access Control**
- [ ] Log in as Admin user
- [ ] Verify admin button visible and enabled
- [ ] Log out and log in as non-admin user
- [ ] Verify admin button hidden/disabled

**Test 1.3: User Profile**
- [ ] Click user profile button
- [ ] Verify user control loads
- [ ] Verify user details display correctly (name, email, mobile)

**Test 1.4: Logout**
- [ ] Click logout button
- [ ] Verify confirmation dialog
- [ ] Confirm logout
- [ ] Verify return to login screen

---

#### Test Suite 2: Medicine Search & Selection

**Test 2.1: Medicine Autocomplete**
- [ ] Click in medicine search box
- [ ] Type partial medicine name (e.g., "para")
- [ ] Verify autocomplete suggestions appear
- [ ] Select medicine from dropdown
- [ ] Verify selection populates search box

**Test 2.2: Medicine Search**
- [ ] Enter medicine name
- [ ] Click search button (or press Enter)
- [ ] Verify medicine details load:
  - [ ] Price displays
  - [ ] Stock quantity displays
  - [ ] Manufacturing date displays
  - [ ] Expiry date displays
  - [ ] Allowed discount displays (if applicable)

**Test 2.3: Invalid Medicine**
- [ ] Enter non-existent medicine name
- [ ] Click search
- [ ] Verify error message: "Please select a valid medicine from the list."

**Test 2.4: Search Box Placeholder**
- [ ] Focus on empty search box
- [ ] Verify placeholder text disappears
- [ ] Leave box empty and click away
- [ ] Verify placeholder text reappears: "Search for medicine..."

---

#### Test Suite 3: Billing Operations

**Test 3.1: Bill Item Addition**
- [ ] Search and select medicine
- [ ] Enter quantity (e.g., 5)
- [ ] Verify amount calculates (quantity × price)
- [ ] Click "Add to Bill"
- [ ] Verify item appears in DataGridView with:
  - [ ] Medicine name
  - [ ] Quantity
  - [ ] Amount

**Test 3.2: Quantity Increment/Decrement**
- [ ] Click quantity up button
- [ ] Verify quantity increases
- [ ] Verify amount recalculates
- [ ] Click quantity down button
- [ ] Verify quantity decreases
- [ ] Verify amount recalculates
- [ ] Decrease to 1 and click down again
- [ ] Verify quantity stays at 1 (minimum)

**Test 3.3: Manual Quantity Entry**
- [ ] Click in quantity field
- [ ] Type numeric value
- [ ] Verify amount updates
- [ ] Attempt to type non-numeric character
- [ ] Verify non-numeric input rejected

**Test 3.4: Multiple Items**
- [ ] Add first medicine to bill
- [ ] Search and add second medicine
- [ ] Add third medicine with different quantity
- [ ] Verify all items appear in grid
- [ ] Verify total amount updates correctly

**Test 3.5: Bill Creation**
- [ ] Add one or more items
- [ ] Enter customer name (optional)
- [ ] Enter customer mobile (optional)
- [ ] Click "Create Bill"
- [ ] Verify confirmation dialog
- [ ] Confirm bill creation
- [ ] Verify success message
- [ ] Verify bill grid clears
- [ ] Verify total amount resets to $0.00

**Test 3.6: Stock Validation**
- [ ] Select medicine with limited stock (e.g., 3 in stock)
- [ ] Enter quantity exceeding stock (e.g., 5)
- [ ] Attempt to create bill
- [ ] Verify error message: "Not enough stock for {medicine}. Available stock: 3"
- [ ] Verify transaction rolled back (stock unchanged)

**Test 3.7: Discount Application**
- [ ] Select medicine with active discount event
- [ ] Verify "Allowed Discount" shows percentage
- [ ] Verify price reflects discounted amount
- [ ] Add to bill and verify discounted price used

**Test 3.8: Bill Reset**
- [ ] Add items to bill
- [ ] Enter customer details
- [ ] Click "Reset" button
- [ ] Verify all fields clear:
  - [ ] Medicine selection
  - [ ] Quantity
  - [ ] Amount
  - [ ] Stock display
  - [ ] Dates
  - [ ] Customer name
  - [ ] Customer mobile

**Test 3.9: Empty Bill Validation**
- [ ] Without adding items, click "Create Bill"
- [ ] Verify error message: "No items to create a bill."

---

#### Test Suite 4: Database Integration

**Test 4.1: Medicine Data Retrieval**
- [ ] Search for medicine
- [ ] Verify data populated from database:
  - [ ] Selling rate
  - [ ] Stock quantity
  - [ ] Manufacturing date
  - [ ] Expiry date

**Test 4.2: Transaction Recording**
- [ ] Create bill with multiple items
- [ ] Check database transactions table
- [ ] Verify records created with:
  - [ ] Unique transaction ID
  - [ ] Correct timestamp
  - [ ] Medicine names
  - [ ] Quantities
  - [ ] Amounts
  - [ ] Customer details (if provided)

**Test 4.3: Stock Update**
- [ ] Note current stock of medicine (e.g., 50)
- [ ] Create bill with quantity 5
- [ ] Refresh medicine search
- [ ] Verify stock reduced to 45

**Test 4.4: Earnings Update**
- [ ] Note current earnings (check database earning table)
- [ ] Create bill
- [ ] Verify earning table updated for:
  - [ ] Weekly period
  - [ ] Monthly period
  - [ ] Yearly period
  - [ ] Overall
- [ ] Verify investment, earnings, profit calculated correctly

**Test 4.5: Database Transaction Rollback**
- [ ] Attempt to create bill with invalid data (e.g., exceeds stock)
- [ ] Verify transaction rollback
- [ ] Verify stock unchanged
- [ ] Verify no transaction record created

**Test 4.6: Concurrent Database Access**
- [ ] Perform database operation (create bill)
- [ ] While in progress, attempt another operation
- [ ] Verify no deadlocks or connection errors

---

#### Test Suite 5: API Integration

**Test 5.1: Event Loading**
- [ ] Launch application (or navigate to dashboard)
- [ ] Verify ongoing event loads from API (https://localhost:5001/api/events/ongoing)
- [ ] If event exists, verify display:
  - [ ] Event name
  - [ ] Discount percentage
  - [ ] Medicine/category type
- [ ] If no event, verify message displays

**Test 5.2: API Error Handling**
- [ ] Stop API server (if controllable) or disconnect network
- [ ] Launch application
- [ ] Verify error message displays: "Error loading event"
- [ ] Verify application continues to function (doesn't crash)

---

#### Test Suite 6: UI/UX Validation

**Test 6.1: Form Layout**
- [ ] Open each form in application
- [ ] Verify layout renders correctly:
  - [ ] Labels aligned
  - [ ] Textboxes positioned correctly
  - [ ] Buttons visible and styled
  - [ ] Panels and containers sized properly

**Test 6.2: Font Rendering**
- [ ] Verify custom fonts display (Segoe UI, Roboto)
- [ ] Check date label font (Segoe UI, 18pt)
- [ ] Check time label font (Roboto, 16pt, Bold)
- [ ] Verify all text readable

**Test 6.3: Color Scheme**
- [ ] Verify hover color on user button (orange: 255,165,0)
- [ ] Verify default colors intact
- [ ] Check foreground/background colors on controls

**Test 6.4: DataGridView Display**
- [ ] Add items to bill
- [ ] Verify DataGridView:
  - [ ] Columns display: Medicine Name, Quantity, Amount
  - [ ] Rows formatted correctly
  - [ ] Amount column formatted as currency (N2)
  - [ ] Auto-sizing works (AllCells, then Fill)

**Test 6.5: Timer Functionality**
- [ ] Observe date/time labels
- [ ] Verify updates every second
- [ ] Verify Nepali time displays correctly (UTC + 5:45)
- [ ] Verify date format: yyyy-MM-dd
- [ ] Verify time format: hh:mm:ss tt (12-hour with AM/PM)

**Test 6.6: Window Dragging**
- [ ] Click and drag panel4 area
- [ ] Verify window moves (P/Invoke SendMessage functionality)

---

#### Test Suite 7: Navigation & User Controls

**Test 7.1: Load User Controls**
- [ ] Click "Manage Medicines" button
- [ ] Verify mngMedForm user control loads
- [ ] Click "Customer Profile" button
- [ ] Verify customProForm loads
- [ ] Click "Admin" button (as admin)
- [ ] Verify adminBtnForm loads
- [ ] Click "Earnings" button
- [ ] Verify earnBtnForm loads

**Test 7.2: Bill Button Navigation**
- [ ] Load a user control (e.g., medicine management)
- [ ] Click "Bill" button
- [ ] Verify user control unloads
- [ ] Verify dashboard visible again

**Test 7.3: Panel Management**
- [ ] Load user control
- [ ] Verify newWindPanel brought to front
- [ ] Verify user control fills panel (DockStyle.Fill)
- [ ] Click bill button
- [ ] Verify panel sent to back

---

#### Test Suite 8: Performance Testing

**Test 8.1: Application Startup Time**
- [ ] Close application
- [ ] Launch application
- [ ] Measure time to login screen (should be < 5 seconds)

**Test 8.2: Form Loading Performance**
- [ ] Click through various forms
- [ ] Verify each form loads within 1-2 seconds
- [ ] No noticeable lag or freezing

**Test 8.3: Database Query Performance**
- [ ] Search for medicine
- [ ] Verify results appear within 1 second
- [ ] Repeat with multiple searches
- [ ] Verify consistent performance

**Test 8.4: Large Dataset Handling**
- [ ] Add 20+ items to bill (if possible)
- [ ] Verify DataGridView renders smoothly
- [ ] Scroll through items
- [ ] Verify no lag

**Test 8.5: Memory Usage**
- [ ] Monitor application memory usage (Task Manager)
- [ ] Perform various operations for 10-15 minutes
- [ ] Verify no memory leaks (steady or slight growth only)

---

### Smoke Tests (Quick Validation)

**Quick 5-Minute Smoke Test** (after each build):

1. **Launch**: Application starts without crash
2. **Login**: Successful authentication
3. **Search**: Find medicine, verify details load
4. **Bill**: Add item, create bill, verify database update
5. **Navigate**: Switch between 2-3 user controls

**If all smoke tests pass:** Proceed to comprehensive testing

**If any smoke test fails:** Debug before comprehensive testing

---

### Behavioral Change Validation

Specific tests for the 5 identified behavioral changes (see [Breaking Changes Catalog](#breaking-changes-catalog)):

**Test BC-1: DateTime Parsing**
- [ ] Verify Timer_Tick method displays correct date/time
- [ ] Check nepaliTime calculation (UTC + 5:45 offset)
- [ ] Verify date formatting (yyyy-MM-dd)
- [ ] Verify time formatting (hh:mm:ss tt)

**Test BC-2: String Comparison**
- [ ] Test medicine search (case-insensitive matching)
- [ ] Verify autocomplete suggestions work
- [ ] Test with various casing (e.g., "aspirin", "ASPIRIN", "Aspirin")

**Test BC-3: Async/Await**
- [ ] Verify LoadOngoingEvent() executes without blocking UI
- [ ] Test HttpClient connectivity
- [ ] Verify JSON deserialization (Newtonsoft.Json)

**Test BC-4: Decimal Parsing**
- [ ] Test GetTotalAmount() calculation
- [ ] Verify currency formatting (N2 format)
- [ ] Test with various amounts (small, large, decimal values)

**Test BC-5: Database Parameter Handling**
- [ ] Test parameterized queries (@medicineName, @quantity, etc.)
- [ ] Verify no SQL injection vulnerabilities
- [ ] Test special characters in medicine names

---

### Test Result Documentation

**For Each Test:**
- [ ] Mark as Pass ✅ or Fail ❌
- [ ] If failed, note error details
- [ ] Apply fix and retest
- [ ] Document resolution

**Final Test Report Should Include:**
- Total tests executed
- Pass/fail counts
- Any known issues (with workarounds)
- Performance metrics (startup time, query time)
- Comparison to .NET Framework version (regressions?)

---

### Success Criteria

**All tests must pass before upgrade considered complete:**
- ✅ All smoke tests pass
- ✅ All functional tests pass
- ✅ No behavioral regressions
- ✅ Performance acceptable (or improved)
- ✅ Database operations functional
- ✅ API integration working
- ✅ UI renders correctly
- ✅ All user workflows complete successfully

---

## Complexity & Effort Assessment

### Per-Project Complexity

| Project | Complexity | LOC | API Issues | Package Issues | Risk | Notes |
|---------|-----------|-----|-----------|----------------|------|-------|
| PharmaCare.csproj | Medium | 6,189 | 7,703 | 9 | Medium | High API count but standard Windows Forms migration |

**Complexity Rating Explanation:**

**Medium Complexity Factors:**
- ✅ Single project (simple structure)
- ✅ No project dependencies (no coordination needed)
- ✅ All packages compatible (no blocking dependencies)
- ⚠️ 7,703 API issues (mostly Windows Forms type references)
- ⚠️ Legacy project format requires conversion
- ✅ Standard migration pattern (well-documented)

**Not High Complexity Because:**
- API issues are predominantly Windows Forms controls (auto-resolved by framework support)
- No custom/complex dependency chains
- No security vulnerabilities requiring immediate fixes
- No incompatible packages requiring major refactoring
- Well-supported migration path (.NET Framework → .NET 10.0 Windows Forms)

### Phase Complexity Assessment

**Phase 0: Prerequisites** - Low
- Verify .NET 10.0 SDK installed
- Confirm Windows Desktop workload available
- Estimated effort: Minimal (verification only, likely already installed)

**Phase 1: Atomic Upgrade** - Medium
- Convert legacy project to SDK-style
- Update target framework to net10.0-windows
- Update 4 packages, remove 5 packages
- Build solution and address compilation errors
- Estimated effort: Moderate (follows standard patterns, some debugging expected)

**Phase 2: Testing & Validation** - Medium
- Functional testing of all application features
- Database connectivity testing
- API integration testing
- UI/UX verification
- Estimated effort: Moderate (comprehensive testing of pharmacy management features)

### Dependency Ordering Complexity

**Not Applicable** - Single project requires no dependency sequencing.

### Resource Requirements

**Skill Levels:**
- **.NET Migration Experience**: Intermediate (standard Windows Forms migration)
- **Windows Forms Knowledge**: Intermediate (understanding of legacy controls and modern alternatives)
- **NuGet Package Management**: Basic (package updates/removals)
- **MySQL**: Basic (verify connectivity, no schema changes)
- **Testing**: Intermediate (functional testing of business logic)

**Parallel Execution Capacity:**
- Not applicable (single project, sequential execution)

**Tooling Requirements:**
- Visual Studio 2022 (17.8+) or VS Code with C# extension
- .NET 10.0 SDK
- Windows Desktop workload
- MySQL database (existing instance)
- Git (source control)

---

## Source Control Strategy

### Branching Strategy

**Current State:**
- **Main Branch**: `main` - Contains .NET Framework 4.8 version (untouched during upgrade)
- **Upgrade Branch**: `upgrade-to-NET10` - Isolated branch for all upgrade work (created and active)
- **Source Branch**: `main` - Starting point for upgrade

**All-At-Once Source Control Guidance:**

The All-At-Once strategy benefits from a **single commit approach** for the core upgrade work, as all changes are interdependent:

1. **Atomic Project Upgrade** → Single commit
2. **Testing Fixes** → Separate commits (as needed)
3. **Final Validation** → Optional commit

This creates a clean history where the upgrade is a single logical change.

---

### Commit Strategy

#### Checkpoint 1: Pre-Upgrade Baseline
**Status:** ✅ **Already Completed**

```bash
git add -A
git commit -m "Pre-upgrade checkpoint: Committing pending changes before .NET 10.0 upgrade"
git checkout -b upgrade-to-NET10
```

**Purpose:** Preserve clean starting point

---

#### Checkpoint 2: Project Conversion & Framework Update
**When:** After completing all changes in Phase 1 (Atomic Upgrade)

**Single Coordinated Commit:**
```bash
git add PharmaCare.csproj
git add packages.config  # (if removing)
git add App.config       # (if modified)
git add -A               # (capture any other project file changes)
git commit -m "Upgrade PharmaCare to .NET 10.0

- Convert project to SDK-style format
- Update target framework: net48 → net10.0-windows
- Enable Windows Forms support
- Remove 5 framework-included packages (System.Buffers, System.Memory, etc.)
- Upgrade 4 packages to version 10.0.3
- Add System.Drawing.Common package reference
- Project builds with 0 errors

All changes applied as single atomic operation per All-At-Once strategy."
```

**What's Included:**
- Project file conversion
- Framework update
- All package changes
- Any immediate compilation fixes (designer regeneration, etc.)

**Rationale:** These changes are interdependent and form a single logical unit. Splitting would create non-working intermediate states.

---

#### Checkpoint 3: Compilation Error Fixes (if needed)
**When:** After addressing any build errors from Step 6

**If Significant Code Changes Required:**
```bash
git add <affected-files>
git commit -m "Fix compilation errors post-upgrade

- Replace legacy controls (StatusBar → StatusStrip, etc.)
- Add missing using statements
- Regenerate designer files
- [Other specific fixes]

Solution now builds with 0 errors."
```

**If Only Minor Fixes:**
- Amend previous commit: `git commit --amend --no-edit`

---

#### Checkpoint 4: Testing & Validation Fixes
**When:** After comprehensive testing reveals issues

**For Each Functional Fix:**
```bash
git add <affected-files>
git commit -m "Fix [specific issue found in testing]

- [Describe problem]
- [Describe solution]
- [Reference test case]"
```

**Examples:**
```bash
git commit -m "Fix decimal parsing in GetTotalAmount

- Updated NumberStyles to handle .NET 10.0 parsing behavior
- Verified currency calculations work correctly
- Test Suite 8.4 now passes"
```

---

#### Checkpoint 5: Final Verification
**When:** All tests pass, ready for merge

**Optional Final Commit:**
```bash
git add README.md  # (if updating documentation)
git add CHANGELOG.md  # (if maintaining changelog)
git commit -m "Update documentation for .NET 10.0 upgrade

- Update README with .NET 10.0 requirements
- Document breaking changes
- Update build instructions"
```

---

### Commit Message Format

**Template:**
```
<Subject Line - Imperative mood, max 72 chars>

<Blank Line>

<Body - Detailed explanation>
- Bullet points for changes
- Reference issue numbers if applicable
- Explain why, not just what

<Blank Line>

<Footer - Optional>
- Breaking Changes: <description>
- References: <links>
```

**Examples:**

✅ **Good:**
```
Upgrade PharmaCare to .NET 10.0

- Convert project to SDK-style format
- Update target framework to net10.0-windows
- Update NuGet packages for .NET 10.0 compatibility

All changes applied atomically per All-At-Once strategy.
Solution builds successfully with 0 errors.
```

❌ **Bad:**
```
Updated project file
```

---

### Review and Merge Process

#### Pre-Merge Checklist

**Before creating pull request / merging to main:**

- [ ] All commits reviewed for quality
- [ ] Commit messages descriptive and clear
- [ ] No temporary/debug commits (squash if needed)
- [ ] All tests passing
- [ ] No build warnings (or warnings documented)
- [ ] Code reviewed (self-review at minimum)
- [ ] Documentation updated (README, wiki, etc.)

#### Pull Request (if using PR workflow)

**PR Title:**
```
Upgrade PharmaCare from .NET Framework 4.8 to .NET 10.0
```

**PR Description Template:**
```markdown
## Overview
This PR upgrades PharmaCare from .NET Framework 4.8 to .NET 10.0 using the All-At-Once strategy.

## Changes
- ✅ Project converted to SDK-style format
- ✅ Target framework updated to net10.0-windows
- ✅ 5 packages removed (now in framework)
- ✅ 4 packages upgraded to version 10.0.3
- ✅ 1 package added (System.Drawing.Common)
- ✅ All compilation errors resolved
- ✅ All functional tests passing

## Testing
- [x] Application launches successfully
- [x] All user workflows tested
- [x] Database connectivity verified
- [x] API integration verified
- [x] Performance acceptable
- [x] No regressions detected

## Breaking Changes
None for end users. See [Breaking Changes Catalog](plan.md#breaking-changes-catalog) for technical details.

## Rollback Plan
If issues arise post-merge, revert merge commit and return to .NET Framework 4.8 version on main branch.

## Checklist
- [x] All tests pass
- [x] No build errors
- [x] Documentation updated
- [x] Ready for review
```

#### Merge Criteria

**Merge to main when:**
1. ✅ All checklist items complete
2. ✅ All tests passing
3. ✅ Code review approved (if team process requires)
4. ✅ No blocking issues identified

**Merge Method:**
- **Recommended**: Merge commit (preserves upgrade branch history)
- **Alternative**: Squash merge (if many small test fix commits)
- **Not Recommended**: Rebase (loses upgrade branch context)

**Merge Command:**
```bash
git checkout main
git merge upgrade-to-NET10 --no-ff -m "Merge upgrade-to-NET10: Upgrade PharmaCare to .NET 10.0"
git push origin main
```

---

### Post-Merge

**After Successful Merge:**

1. **Tag Release** (optional but recommended):
```bash
git tag -a v2.0.0-net10.0 -m "PharmaCare v2.0.0 - .NET 10.0 Release"
git push origin v2.0.0-net10.0
```

2. **Archive Upgrade Branch** (optional):
```bash
# Keep branch for reference, or delete if no longer needed
git branch -d upgrade-to-NET10  # Local delete
git push origin --delete upgrade-to-NET10  # Remote delete
```

3. **Update CI/CD** (if applicable):
   - Update build scripts to use .NET 10.0 SDK
   - Update deployment configurations
   - Verify automated builds pass

---

### Rollback Procedures

**If Issues Discovered Post-Merge:**

**Option 1: Revert Merge (Safest)**
```bash
git revert -m 1 <merge-commit-hash>
git push origin main
```
Returns main to .NET Framework 4.8 version.

**Option 2: Fix Forward**
```bash
git checkout -b hotfix-net10-issue
# Apply fixes
git commit -m "Fix [issue] in .NET 10.0 version"
git checkout main
git merge hotfix-net10-issue
git push origin main
```

**Option 3: Reset to Previous State** (destructive, avoid if possible)
```bash
git reset --hard <commit-before-merge>
git push origin main --force  # ⚠️ Use with extreme caution
```

---

### Source Control Best Practices

1. **Commit Frequently During Development**: Small commits during work, squash before merge if needed
2. **Meaningful Commit Messages**: Explain why changes made, not just what
3. **Keep upgrade-to-NET10 Branch Clean**: Rebase/squash test commits before merge
4. **Never Force Push to main**: Preserve history integrity
5. **Tag Releases**: Use semantic versioning for clarity
6. **Document Breaking Changes**: In commit messages and PR descriptions

---

### All-At-Once Strategy Considerations

**Why Single Commit for Core Upgrade:**
- Project conversion, framework update, and package changes are interdependent
- Intermediate states are non-functional (can't build)
- Clean history: one commit = one logical change
- Easy rollback: revert single commit if needed

**Why Separate Commits for Test Fixes:**
- Testing reveals different categories of issues
- Each fix is independent and functional
- Enables granular rollback if specific fix causes problems
- Better commit history for future reference

---

## Success Criteria

### Technical Criteria

The upgrade is technically successful when all of the following are met:

#### Project Configuration
- [ ] Project file is SDK-style format (`<Project Sdk="Microsoft.NET.Sdk">`)
- [ ] Target framework is `net10.0-windows`
- [ ] `<UseWindowsForms>true</UseWindowsForms>` property set
- [ ] Output type is `WinExe`
- [ ] All required properties preserved (AssemblyName, RootNamespace, etc.)

#### Package Management
- [ ] 5 framework-included packages removed:
  - [ ] System.Buffers
  - [ ] System.Memory
  - [ ] System.Numerics.Vectors
  - [ ] System.Threading.Tasks.Extensions
  - [ ] System.ValueTuple
- [ ] 4 packages upgraded to version 10.0.3:
  - [ ] Microsoft.Bcl.TimeProvider
  - [ ] Microsoft.Extensions.Logging.Abstractions
  - [ ] System.Configuration.ConfigurationManager
  - [ ] System.Diagnostics.DiagnosticSource
- [ ] System.Drawing.Common package added (version 10.0.3)
- [ ] 19 compatible packages unchanged (MySql.Data, BouncyCastle, etc.)
- [ ] No package version conflicts
- [ ] All packages restored successfully

#### Build Success
- [ ] Solution builds without errors
- [ ] Zero compilation errors
- [ ] Warnings reviewed and understood (or zero warnings)
- [ ] Output executable generated in bin/Debug/net10.0-windows/
- [ ] All dependencies copied to output directory
- [ ] App.config copied to output (if present)

#### Application Functionality
- [ ] Application launches successfully
- [ ] Main window renders correctly
- [ ] No startup exceptions
- [ ] All forms load without errors
- [ ] Database connectivity works (MySQL)
- [ ] API integration works (event loading)
- [ ] All user workflows functional

#### Breaking Changes Resolved
- [ ] Windows Forms type references resolved (automatic via net10.0-windows)
- [ ] System.Drawing type references resolved (via System.Drawing.Common package)
- [ ] Legacy controls replaced with modern equivalents (if any were present)
- [ ] Configuration system works (via System.Configuration.ConfigurationManager)
- [ ] Identity/JWT functionality works (via modern IdentityModel packages)

#### No Security Vulnerabilities
- [ ] No security vulnerabilities introduced in package updates
- [ ] All packages at secure versions
- [ ] No vulnerable dependencies detected

---

### Quality Criteria

The upgrade meets quality standards when:

#### Code Quality Maintained
- [ ] No degradation in code structure
- [ ] Coding patterns preserved
- [ ] No technical debt introduced
- [ ] Designer files regenerated cleanly (if needed)

#### Test Coverage Maintained
- [ ] All manually tested workflows pass
- [ ] Test coverage equivalent to .NET Framework version
- [ ] No regressions in tested functionality

#### Documentation Updated
- [ ] README.md reflects .NET 10.0 requirements
- [ ] Build instructions updated for .NET 10.0 SDK
- [ ] Any wiki/documentation reflects new framework
- [ ] Upgrade plan.md committed to repository

#### Performance Maintained or Improved
- [ ] Application startup time acceptable (≤ previous version)
- [ ] Form loading performance acceptable
- [ ] Database query performance acceptable
- [ ] No memory leaks detected
- [ ] UI responsiveness maintained

---

### Process Criteria

The upgrade process is properly executed when:

#### All-At-Once Strategy Principles Applied
- [ ] All project changes applied in single atomic operation
- [ ] No intermediate non-functional states created
- [ ] Framework update, package updates, and fixes coordinated
- [ ] Single comprehensive testing phase completed

#### Source Control Strategy Followed
- [ ] Upgrade work isolated in upgrade-to-NET10 branch
- [ ] Main branch untouched during upgrade
- [ ] Meaningful commit messages used
- [ ] Atomic upgrade committed as single logical change
- [ ] Test fixes committed separately (if needed)
- [ ] Commit history clean and reviewable

#### Testing Strategy Executed
- [ ] Smoke tests completed and passed
- [ ] Comprehensive functional tests completed
- [ ] All test suites executed (Authentication, Billing, Database, API, UI, etc.)
- [ ] Behavioral change validations completed
- [ ] Performance testing completed
- [ ] Test results documented

#### Risk Mitigation Applied
- [ ] Source control isolation maintained (branch strategy)
- [ ] Breaking changes catalog referenced during fixes
- [ ] Contingency plans understood (rollback procedures)
- [ ] No blocking issues unresolved

---

### Functional Success Criteria

#### Critical User Workflows

**All critical workflows must complete successfully:**

**Workflow 1: User Authentication**
- [ ] User can log in with valid credentials
- [ ] User sees personalized greeting
- [ ] Role-based access control works (admin/non-admin)
- [ ] User can log out

**Workflow 2: Medicine Search & Selection**
- [ ] User can search for medicine
- [ ] Autocomplete suggestions appear
- [ ] Medicine details load correctly
- [ ] Discount information displays (if applicable)

**Workflow 3: Bill Creation**
- [ ] User can add items to bill
- [ ] Quantities can be adjusted
- [ ] Amounts calculate correctly
- [ ] Bill can be created and saved
- [ ] Database updated correctly (transaction, stock, earnings)

**Workflow 4: Inventory Management**
- [ ] Stock levels display correctly
- [ ] Stock validation prevents overselling
- [ ] Stock updates after bill creation

**Workflow 5: Navigation**
- [ ] User can navigate between forms
- [ ] User controls load properly
- [ ] Dashboard returns correctly
- [ ] No navigation errors

---

### Business Success Criteria

The upgrade serves business needs when:

#### No Business Disruption
- [ ] All business operations continue without interruption
- [ ] No data loss or corruption
- [ ] Transaction integrity maintained
- [ ] Customer-facing functionality unchanged

#### Future-Proofing Achieved
- [ ] Application running on Long Term Support (LTS) framework (.NET 10.0)
- [ ] Modern platform enables future enhancements
- [ ] Security improved through modern framework
- [ ] Performance baseline maintained or improved

#### Compliance Maintained
- [ ] Database operations comply with data integrity requirements
- [ ] Transaction handling meets business rules
- [ ] Audit trails preserved (transaction logging)

---

### Definition of Done

**The upgrade is COMPLETE and ready for production when:**

✅ **All Technical Criteria met** (build, packages, configuration)  
✅ **All Quality Criteria met** (code quality, documentation, performance)  
✅ **All Process Criteria met** (strategy followed, testing completed, source control proper)  
✅ **All Functional Success Criteria met** (critical workflows pass)  
✅ **All Business Success Criteria met** (no disruption, future-proofed, compliant)

**AND:**

✅ **Final Sign-Off:**
- [ ] Development team confirms all criteria met
- [ ] Testing team confirms all tests pass
- [ ] Business stakeholders confirm functionality acceptable
- [ ] Ready to merge upgrade-to-NET10 branch to main
- [ ] Ready to deploy to production (or staging first)

---

### Post-Upgrade Success Indicators

**After deployment to production, monitor for:**

**Week 1:**
- [ ] No crashes or exceptions reported
- [ ] User workflows complete without issues
- [ ] Database operations functioning correctly
- [ ] Performance metrics acceptable

**Month 1:**
- [ ] No unexpected behavior reported
- [ ] Error logs clean (or errors understood and acceptable)
- [ ] User satisfaction maintained
- [ ] Business operations running smoothly

**Ongoing:**
- [ ] Framework updates available from Microsoft
- [ ] Security patches applied as released
- [ ] NuGet package updates applied regularly
- [ ] .NET 10.0 LTS support active (until 2028)

---

### Rollback Criteria

**Trigger rollback if:**

❌ Application fails to launch after upgrade  
❌ Critical business workflow fails  
❌ Data corruption detected  
❌ Security vulnerability introduced  
❌ Performance degradation >20%  
❌ Unresolvable blocking issues within acceptable timeframe

**Rollback Procedure:** See [Source Control Strategy - Rollback Procedures](#rollback-procedures)

---

### Success Declaration

**Official Success Statement:**

> The PharmaCare .NET Framework 4.8 to .NET 10.0 upgrade is **COMPLETE and SUCCESSFUL** when:
> 
> 1. All success criteria above are met ✓
> 2. Upgrade branch merged to main ✓
> 3. Production deployment successful ✓
> 4. Week 1 monitoring shows no issues ✓
> 
> **Upgrade Status:** [PENDING / IN PROGRESS / COMPLETE]  
> **Completion Date:** [To be filled upon completion]  
> **Approved By:** [Name/Role]

---

**Congratulations on completing the .NET 10.0 upgrade!** 🎉

Your PharmaCare application is now running on the latest Long Term Support framework, with improved security, performance, and a foundation for future enhancements.
