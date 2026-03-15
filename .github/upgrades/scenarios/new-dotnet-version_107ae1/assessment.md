# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

## Table of Contents

- [Executive Summary](#executive-Summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
- [Aggregate NuGet packages details](#aggregate-nuget-packages-details)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Projects Relationship Graph](#projects-relationship-graph)
- [Project Details](#project-details)

  - [PharmaCare.csproj](#pharmacarecsproj)


## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 1 | All require upgrade |
| Total NuGet Packages | 28 | 4 need upgrade |
| Total Code Files | 27 |  |
| Total Code Files with Incidents | 24 |  |
| Total Lines of Code | 6189 |  |
| Total Number of Issues | 7714 |  |
| Estimated LOC to modify | 7703+ | at least 124.5% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :--- |
| [PharmaCare.csproj](#pharmacarecsproj) | net48 | 🟡 Medium | 9 | 7703 | 7703+ | ClassicWinForms, Sdk Style = False |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 24 | 85.7% |
| ⚠️ Incompatible | 0 | 0.0% |
| 🔄 Upgrade Recommended | 4 | 14.3% |
| ***Total NuGet Packages*** | ***28*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 6675 | High - Require code changes |
| 🟡 Source Incompatible | 1023 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 5 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 5696 |  |
| ***Total APIs Analyzed*** | ***13399*** |  |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |
| BouncyCastle.Cryptography | 2.3.1 |  | [PharmaCare.csproj](#pharmacarecsproj) | ✅Compatible |
| Google.Protobuf | 3.26.1 |  | [PharmaCare.csproj](#pharmacarecsproj) | ✅Compatible |
| K4os.Compression.LZ4 | 1.3.8 |  | [PharmaCare.csproj](#pharmacarecsproj) | ✅Compatible |
| K4os.Compression.LZ4.Streams | 1.3.8 |  | [PharmaCare.csproj](#pharmacarecsproj) | ✅Compatible |
| K4os.Hash.xxHash | 1.0.8 |  | [PharmaCare.csproj](#pharmacarecsproj) | ✅Compatible |
| Microsoft.Bcl.AsyncInterfaces | 10.0.3 |  | [PharmaCare.csproj](#pharmacarecsproj) | ✅Compatible |
| Microsoft.Bcl.TimeProvider | 8.0.1 | 10.0.3 | [PharmaCare.csproj](#pharmacarecsproj) | NuGet package upgrade is recommended |
| Microsoft.Extensions.Logging.Abstractions | 2.1.0 | 10.0.3 | [PharmaCare.csproj](#pharmacarecsproj) | NuGet package upgrade is recommended |
| Microsoft.IdentityModel.Abstractions | 8.16.0 |  | [PharmaCare.csproj](#pharmacarecsproj) | ✅Compatible |
| Microsoft.IdentityModel.JsonWebTokens | 8.16.0 |  | [PharmaCare.csproj](#pharmacarecsproj) | ✅Compatible |
| Microsoft.IdentityModel.Logging | 8.16.0 |  | [PharmaCare.csproj](#pharmacarecsproj) | ✅Compatible |
| Microsoft.IdentityModel.Tokens | 8.16.0 |  | [PharmaCare.csproj](#pharmacarecsproj) | ✅Compatible |
| MySql.Data | 9.0.0 |  | [PharmaCare.csproj](#pharmacarecsproj) | ✅Compatible |
| NuGet.Frameworks | 6.11.0 |  | [PharmaCare.csproj](#pharmacarecsproj) | ✅Compatible |
| System.Buffers | 4.6.1 |  | [PharmaCare.csproj](#pharmacarecsproj) | NuGet package functionality is included with framework reference |
| System.Configuration.ConfigurationManager | 8.0.0 | 10.0.3 | [PharmaCare.csproj](#pharmacarecsproj) | NuGet package upgrade is recommended |
| System.Diagnostics.DiagnosticSource | 8.0.1 | 10.0.3 | [PharmaCare.csproj](#pharmacarecsproj) | NuGet package upgrade is recommended |
| System.IdentityModel.Tokens.Jwt | 8.16.0 |  | [PharmaCare.csproj](#pharmacarecsproj) | ✅Compatible |
| System.IO.Pipelines | 10.0.3 |  | [PharmaCare.csproj](#pharmacarecsproj) | ✅Compatible |
| System.Memory | 4.6.3 |  | [PharmaCare.csproj](#pharmacarecsproj) | NuGet package functionality is included with framework reference |
| System.Net.Http.Json | 10.0.3 |  | [PharmaCare.csproj](#pharmacarecsproj) | ✅Compatible |
| System.Numerics.Vectors | 4.6.1 |  | [PharmaCare.csproj](#pharmacarecsproj) | NuGet package functionality is included with framework reference |
| System.Runtime.CompilerServices.Unsafe | 6.1.2 |  | [PharmaCare.csproj](#pharmacarecsproj) | ✅Compatible |
| System.Text.Encodings.Web | 10.0.3 |  | [PharmaCare.csproj](#pharmacarecsproj) | ✅Compatible |
| System.Text.Json | 10.0.3 |  | [PharmaCare.csproj](#pharmacarecsproj) | ✅Compatible |
| System.Threading.Tasks.Extensions | 4.6.3 |  | [PharmaCare.csproj](#pharmacarecsproj) | NuGet package functionality is included with framework reference |
| System.ValueTuple | 4.6.1 |  | [PharmaCare.csproj](#pharmacarecsproj) | NuGet package functionality is included with framework reference |
| ZstdSharp.Port | 0.8.0 |  | [PharmaCare.csproj](#pharmacarecsproj) | ✅Compatible |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| Windows Forms | 6879 | 89.3% | Windows Forms APIs for building Windows desktop applications with traditional Forms-based UI that are available in .NET on Windows. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>; Option 3 (Legacy): Use Microsoft.NET.Sdk.WindowsDesktop SDK. |
| GDI+ / System.Drawing | 809 | 10.5% | System.Drawing APIs for 2D graphics, imaging, and printing that are available via NuGet package System.Drawing.Common. Note: Not recommended for server scenarios due to Windows dependencies; consider cross-platform alternatives like SkiaSharp or ImageSharp for new code. |
| Windows Forms Legacy Controls | 350 | 4.5% | Legacy Windows Forms controls that have been removed from .NET Core/5+ including StatusBar, DataGrid, ContextMenu, MainMenu, MenuItem, and ToolBar. These controls were replaced by more modern alternatives. Use ToolStrip, MenuStrip, ContextMenuStrip, and DataGridView instead. |
| IdentityModel & Claims-based Security | 8 | 0.1% | Windows Identity Foundation (WIF), SAML, and claims-based authentication APIs that have been replaced by modern identity libraries. WIF was the original identity framework for .NET Framework. Migrate to Microsoft.IdentityModel.* packages (modern identity stack). |
| Legacy Configuration System | 2 | 0.0% | Legacy XML-based configuration system (app.config/web.config) that has been replaced by a more flexible configuration model in .NET Core. The old system was rigid and XML-based. Migrate to Microsoft.Extensions.Configuration with JSON/environment variables; use System.Configuration.ConfigurationManager NuGet package as interim bridge if needed. |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| T:System.Windows.Forms.Label | 1142 | 14.8% | Binary Incompatible |
| T:System.Windows.Forms.TextBox | 578 | 7.5% | Binary Incompatible |
| T:System.Windows.Forms.Panel | 421 | 5.5% | Binary Incompatible |
| T:System.Windows.Forms.Button | 375 | 4.9% | Binary Incompatible |
| P:System.Windows.Forms.Control.Name | 206 | 2.7% | Binary Incompatible |
| P:System.Windows.Forms.Control.Size | 204 | 2.6% | Binary Incompatible |
| T:System.Windows.Forms.Control.ControlCollection | 201 | 2.6% | Binary Incompatible |
| P:System.Windows.Forms.Control.Controls | 201 | 2.6% | Binary Incompatible |
| M:System.Windows.Forms.Control.ControlCollection.Add(System.Windows.Forms.Control) | 198 | 2.6% | Binary Incompatible |
| P:System.Windows.Forms.Control.Location | 196 | 2.5% | Binary Incompatible |
| P:System.Windows.Forms.Control.TabIndex | 189 | 2.5% | Binary Incompatible |
| T:System.Drawing.FontStyle | 160 | 2.1% | Source Incompatible |
| T:System.Drawing.Font | 160 | 2.1% | Source Incompatible |
| T:System.Drawing.GraphicsUnit | 152 | 2.0% | Source Incompatible |
| P:System.Windows.Forms.Label.Text | 135 | 1.8% | Binary Incompatible |
| P:System.Windows.Forms.Control.ForeColor | 110 | 1.4% | Binary Incompatible |
| T:System.Windows.Forms.PictureBox | 108 | 1.4% | Binary Incompatible |
| P:System.Windows.Forms.TextBox.Text | 94 | 1.2% | Binary Incompatible |
| T:System.Windows.Forms.FlatStyle | 93 | 1.2% | Binary Incompatible |
| P:System.Windows.Forms.Label.AutoSize | 91 | 1.2% | Binary Incompatible |
| M:System.Windows.Forms.Label.#ctor | 90 | 1.2% | Binary Incompatible |
| T:System.Windows.Forms.DataGridView | 87 | 1.1% | Binary Incompatible |
| P:System.Windows.Forms.Control.Font | 80 | 1.0% | Binary Incompatible |
| F:System.Drawing.GraphicsUnit.Point | 76 | 1.0% | Source Incompatible |
| M:System.Drawing.Font.#ctor(System.String,System.Single,System.Drawing.FontStyle,System.Drawing.GraphicsUnit,System.Byte) | 76 | 1.0% | Source Incompatible |
| E:System.Windows.Forms.Control.Click | 68 | 0.9% | Binary Incompatible |
| T:System.Windows.Forms.DialogResult | 63 | 0.8% | Binary Incompatible |
| F:System.Drawing.FontStyle.Regular | 59 | 0.8% | Source Incompatible |
| T:System.Windows.Forms.MessageBox | 57 | 0.7% | Binary Incompatible |
| M:System.Windows.Forms.MessageBox.Show(System.String) | 54 | 0.7% | Binary Incompatible |
| T:System.Windows.Forms.ImageLayout | 51 | 0.7% | Binary Incompatible |
| M:System.Windows.Forms.TextBox.#ctor | 40 | 0.5% | Binary Incompatible |
| E:System.Windows.Forms.Control.TextChanged | 39 | 0.5% | Binary Incompatible |
| T:System.Drawing.ContentAlignment | 39 | 0.5% | Source Incompatible |
| T:System.Windows.Forms.DataVisualization.Charting.Chart | 37 | 0.5% | Source Incompatible |
| P:System.Windows.Forms.TextBoxBase.ForeColor | 31 | 0.4% | Binary Incompatible |
| P:System.Windows.Forms.ButtonBase.UseVisualStyleBackColor | 31 | 0.4% | Binary Incompatible |
| P:System.Windows.Forms.Control.BackColor | 30 | 0.4% | Binary Incompatible |
| T:System.Windows.Forms.AutoScaleMode | 30 | 0.4% | Binary Incompatible |
| M:System.Windows.Forms.Button.#ctor | 30 | 0.4% | Binary Incompatible |
| M:System.Windows.Forms.Control.ResumeLayout(System.Boolean) | 29 | 0.4% | Binary Incompatible |
| P:System.Windows.Forms.ButtonBase.FlatStyle | 29 | 0.4% | Binary Incompatible |
| P:System.Windows.Forms.ButtonBase.BackColor | 29 | 0.4% | Binary Incompatible |
| M:System.Windows.Forms.Control.SuspendLayout | 29 | 0.4% | Binary Incompatible |
| M:System.Windows.Forms.Control.PerformLayout | 27 | 0.4% | Binary Incompatible |
| F:System.Windows.Forms.FlatStyle.Flat | 27 | 0.4% | Binary Incompatible |
| T:System.Drawing.Image | 27 | 0.4% | Source Incompatible |
| T:System.Windows.Forms.FlatButtonAppearance | 27 | 0.4% | Binary Incompatible |
| P:System.Windows.Forms.ButtonBase.FlatAppearance | 27 | 0.4% | Binary Incompatible |
| T:System.Windows.Forms.DockStyle | 27 | 0.4% | Binary Incompatible |

## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>⚙️&nbsp;PharmaCare.csproj</b><br/><small>net48</small>"]
    click P1 "#pharmacarecsproj"

```

## Project Details

<a id="pharmacarecsproj"></a>
### PharmaCare.csproj

#### Project Info

- **Current Target Framework:** net48
- **Proposed Target Framework:** net10.0-windows
- **SDK-style**: False
- **Project Kind:** ClassicWinForms
- **Dependencies**: 0
- **Dependants**: 0
- **Number of Files**: 38
- **Number of Files with Incidents**: 24
- **Lines of Code**: 6189
- **Estimated LOC to modify**: 7703+ (at least 124.5% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["PharmaCare.csproj"]
        MAIN["<b>⚙️&nbsp;PharmaCare.csproj</b><br/><small>net48</small>"]
        click MAIN "#pharmacarecsproj"
    end

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 6675 | High - Require code changes |
| 🟡 Source Incompatible | 1023 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 5 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 5696 |  |
| ***Total APIs Analyzed*** | ***13399*** |  |

#### Project Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| Legacy Configuration System | 2 | 0.0% | Legacy XML-based configuration system (app.config/web.config) that has been replaced by a more flexible configuration model in .NET Core. The old system was rigid and XML-based. Migrate to Microsoft.Extensions.Configuration with JSON/environment variables; use System.Configuration.ConfigurationManager NuGet package as interim bridge if needed. |
| IdentityModel & Claims-based Security | 8 | 0.1% | Windows Identity Foundation (WIF), SAML, and claims-based authentication APIs that have been replaced by modern identity libraries. WIF was the original identity framework for .NET Framework. Migrate to Microsoft.IdentityModel.* packages (modern identity stack). |
| GDI+ / System.Drawing | 809 | 10.5% | System.Drawing APIs for 2D graphics, imaging, and printing that are available via NuGet package System.Drawing.Common. Note: Not recommended for server scenarios due to Windows dependencies; consider cross-platform alternatives like SkiaSharp or ImageSharp for new code. |
| Windows Forms Legacy Controls | 350 | 4.5% | Legacy Windows Forms controls that have been removed from .NET Core/5+ including StatusBar, DataGrid, ContextMenu, MainMenu, MenuItem, and ToolBar. These controls were replaced by more modern alternatives. Use ToolStrip, MenuStrip, ContextMenuStrip, and DataGridView instead. |
| Windows Forms | 6879 | 89.3% | Windows Forms APIs for building Windows desktop applications with traditional Forms-based UI that are available in .NET on Windows. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>; Option 3 (Legacy): Use Microsoft.NET.Sdk.WindowsDesktop SDK. |

