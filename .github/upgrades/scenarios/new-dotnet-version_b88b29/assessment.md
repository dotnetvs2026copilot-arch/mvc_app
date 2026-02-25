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

  - [mvc_conversion\mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj)


## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 1 | All require upgrade |
| Total NuGet Packages | 30 | 20 need upgrade |
| Total Code Files | 49 |  |
| Total Code Files with Incidents | 26 |  |
| Total Lines of Code | 2537 |  |
| Total Number of Issues | 761 |  |
| Estimated LOC to modify | 695+ | at least 27.4% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :--- |
| [mvc_conversion\mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | net48 | 🔴 High | 42 | 695 | 695+ | Wap, Sdk Style = False |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 10 | 33.3% |
| ⚠️ Incompatible | 15 | 50.0% |
| 🔄 Upgrade Recommended | 5 | 16.7% |
| ***Total NuGet Packages*** | ***30*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 684 | High - Require code changes |
| 🟡 Source Incompatible | 11 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 991 |  |
| ***Total APIs Analyzed*** | ***1686*** |  |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |
| Antlr | 3.4.1.9004 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | Needs to be replaced with Replace with new package Antlr4=4.6.6 |
| bootstrap | 3.0.0 | 5.3.8 | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | NuGet package contains security vulnerability |
| EntityFramework | 6.1.3 | 6.5.1 | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | NuGet package upgrade is recommended |
| jQuery | 1.10.2 | 3.7.1 | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | NuGet package contains security vulnerability |
| jQuery.Validation | 1.11.1 | 1.21.0 | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | NuGet package contains security vulnerability |
| Microsoft.AspNet.Identity.Core | 2.2.1 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | ⚠️NuGet package is incompatible |
| Microsoft.AspNet.Identity.EntityFramework | 2.2.1 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | ⚠️NuGet package is incompatible |
| Microsoft.AspNet.Identity.Owin | 2.2.1 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | ⚠️NuGet package is incompatible |
| Microsoft.AspNet.Mvc | 5.2.3 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | NuGet package functionality is included with framework reference |
| Microsoft.AspNet.Razor | 3.2.3 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | NuGet package functionality is included with framework reference |
| Microsoft.AspNet.Web.Optimization | 1.1.3 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | ⚠️NuGet package is incompatible |
| Microsoft.AspNet.WebPages | 3.2.3 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | NuGet package functionality is included with framework reference |
| Microsoft.CodeDom.Providers.DotNetCompilerPlatform | 1.0.0 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | NuGet package functionality is included with framework reference |
| Microsoft.jQuery.Unobtrusive.Validation | 3.2.3 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | ⚠️NuGet package is deprecated |
| Microsoft.Net.Compilers | 1.0.0 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | NuGet package functionality is included with framework reference |
| Microsoft.Owin | 3.0.1 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | ⚠️NuGet package is incompatible |
| Microsoft.Owin.Host.SystemWeb | 3.0.1 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | ⚠️NuGet package is incompatible |
| Microsoft.Owin.Security | 3.0.1 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | ⚠️NuGet package is incompatible |
| Microsoft.Owin.Security.Cookies | 3.0.1 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | ⚠️NuGet package is incompatible |
| Microsoft.Owin.Security.Facebook | 3.0.1 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | ⚠️NuGet package is incompatible |
| Microsoft.Owin.Security.Google | 3.0.1 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | ⚠️NuGet package is incompatible |
| Microsoft.Owin.Security.MicrosoftAccount | 3.0.1 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | ⚠️NuGet package is incompatible |
| Microsoft.Owin.Security.OAuth | 3.0.1 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | ⚠️NuGet package is incompatible |
| Microsoft.Owin.Security.Twitter | 3.0.1 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | ⚠️NuGet package is incompatible |
| Microsoft.Web.Infrastructure | 1.0.0.0 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | NuGet package functionality is included with framework reference |
| Modernizr | 2.6.2 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | ✅Compatible |
| Newtonsoft.Json | 6.0.4 | 13.0.4 | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | NuGet package upgrade is recommended |
| Owin | 1.0 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | ⚠️NuGet package is incompatible |
| Respond | 1.2.0 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | ✅Compatible |
| WebGrease | 1.5.2 |  | [mvc_conversion.csproj](#mvc_conversionmvc_conversioncsproj) | ✅Compatible |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| ASP.NET Framework (System.Web) | 517 | 74.4% | Legacy ASP.NET Framework APIs for web applications (System.Web.*) that don't exist in ASP.NET Core due to architectural differences. ASP.NET Core represents a complete redesign of the web framework. Migrate to ASP.NET Core equivalents or consider System.Web.Adapters package for compatibility. |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| T:System.Web.Mvc.ViewResult | 55 | 7.9% | Binary Incompatible |
| T:System.Web.Mvc.ActionResult | 29 | 4.2% | Binary Incompatible |
| P:System.Web.Mvc.Controller.User | 25 | 3.6% | Binary Incompatible |
| T:System.Web.Mvc.RedirectToRouteResult | 25 | 3.6% | Binary Incompatible |
| M:System.Web.Mvc.Controller.View(System.Object) | 25 | 3.6% | Binary Incompatible |
| T:Microsoft.AspNet.Identity.IdentityExtensions | 24 | 3.5% | Binary Incompatible |
| M:Microsoft.AspNet.Identity.IdentityExtensions.GetUserId(System.Security.Principal.IIdentity) | 24 | 3.5% | Binary Incompatible |
| T:Microsoft.AspNet.Identity.Owin.SignInStatus | 22 | 3.2% | Binary Incompatible |
| M:System.Web.Mvc.ValidateAntiForgeryTokenAttribute.#ctor | 20 | 2.9% | Binary Incompatible |
| T:System.Web.Mvc.ValidateAntiForgeryTokenAttribute | 20 | 2.9% | Binary Incompatible |
| M:System.Web.Mvc.HttpPostAttribute.#ctor | 20 | 2.9% | Binary Incompatible |
| T:System.Web.Mvc.HttpPostAttribute | 20 | 2.9% | Binary Incompatible |
| M:System.Web.Mvc.AllowAnonymousAttribute.#ctor | 19 | 2.7% | Binary Incompatible |
| T:System.Web.Mvc.AllowAnonymousAttribute | 19 | 2.7% | Binary Incompatible |
| T:System.Web.Mvc.ModelStateDictionary | 18 | 2.6% | Binary Incompatible |
| P:System.Web.Mvc.Controller.ModelState | 18 | 2.6% | Binary Incompatible |
| M:System.Web.Mvc.Controller.View | 16 | 2.3% | Binary Incompatible |
| M:System.Web.Mvc.Controller.View(System.String) | 13 | 1.9% | Binary Incompatible |
| P:System.Web.Mvc.ModelStateDictionary.IsValid | 13 | 1.9% | Binary Incompatible |
| M:System.Web.Mvc.Controller.RedirectToAction(System.String,System.Object) | 12 | 1.7% | Binary Incompatible |
| P:Microsoft.AspNet.Identity.IdentityResult.Succeeded | 11 | 1.6% | Binary Incompatible |
| M:System.Web.Mvc.Controller.#ctor | 10 | 1.4% | Binary Incompatible |
| P:System.Web.Mvc.ControllerBase.ViewBag | 9 | 1.3% | Binary Incompatible |
| M:System.Web.Mvc.Controller.RedirectToAction(System.String,System.String) | 8 | 1.2% | Binary Incompatible |
| T:System.Web.HttpContextBase | 6 | 0.9% | Source Incompatible |
| P:System.Web.Mvc.Controller.HttpContext | 6 | 0.9% | Binary Incompatible |
| T:Microsoft.AspNet.Identity.IIdentityMessageService | 6 | 0.9% | Binary Incompatible |
| T:Microsoft.AspNet.Identity.Owin.OwinContextExtensions | 6 | 0.9% | Binary Incompatible |
| T:Microsoft.AspNet.Identity.DefaultAuthenticationTypes | 6 | 0.9% | Binary Incompatible |
| T:Owin.AppBuilderExtensions | 6 | 0.9% | Binary Incompatible |
| M:System.Web.Mvc.ModelStateDictionary.AddModelError(System.String,System.String) | 5 | 0.7% | Binary Incompatible |
| M:System.Web.Mvc.Controller.RedirectToAction(System.String) | 5 | 0.7% | Binary Incompatible |
| T:Microsoft.Owin.Security.AuthenticationManagerExtensions | 5 | 0.7% | Binary Incompatible |
| T:System.Web.Optimization.Bundle | 5 | 0.7% | Binary Incompatible |
| M:System.Web.Optimization.BundleCollection.Add(System.Web.Optimization.Bundle) | 5 | 0.7% | Binary Incompatible |
| T:Microsoft.AspNet.Identity.UserLoginInfo | 4 | 0.6% | Binary Incompatible |
| T:System.Web.Mvc.Controller | 4 | 0.6% | Binary Incompatible |
| T:System.Web.Optimization.ScriptBundle | 4 | 0.6% | Binary Incompatible |
| M:System.Web.Optimization.ScriptBundle.#ctor(System.String) | 4 | 0.6% | Binary Incompatible |
| M:System.Web.Mvc.Controller.Dispose(System.Boolean) | 3 | 0.4% | Binary Incompatible |
| P:Microsoft.AspNet.Identity.Owin.ExternalLoginInfo.Login | 3 | 0.4% | Binary Incompatible |
| T:System.Web.Mvc.UrlHelper | 3 | 0.4% | Binary Incompatible |
| P:System.Web.Mvc.Controller.Url | 3 | 0.4% | Binary Incompatible |
| T:Microsoft.AspNet.Identity.IdentityMessage | 3 | 0.4% | Binary Incompatible |
| M:Microsoft.AspNet.Identity.Owin.OwinContextExtensions.GetUserManager''1(Microsoft.Owin.IOwinContext) | 3 | 0.4% | Binary Incompatible |
| M:Microsoft.AspNet.Identity.Owin.OwinContextExtensions.Get''1(Microsoft.Owin.IOwinContext) | 3 | 0.4% | Binary Incompatible |
| F:Microsoft.AspNet.Identity.DefaultAuthenticationTypes.ApplicationCookie | 3 | 0.4% | Binary Incompatible |
| F:Microsoft.AspNet.Identity.Owin.SignInStatus.Failure | 3 | 0.4% | Binary Incompatible |
| F:Microsoft.AspNet.Identity.Owin.SignInStatus.LockedOut | 3 | 0.4% | Binary Incompatible |
| F:Microsoft.AspNet.Identity.Owin.SignInStatus.Success | 3 | 0.4% | Binary Incompatible |

## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>⚙️&nbsp;mvc_conversion.csproj</b><br/><small>net48</small>"]
    click P1 "#mvc_conversionmvc_conversioncsproj"

```

## Project Details

<a id="mvc_conversionmvc_conversioncsproj"></a>
### mvc_conversion\mvc_conversion.csproj

#### Project Info

- **Current Target Framework:** net48
- **Proposed Target Framework:** net10.0
- **SDK-style**: False
- **Project Kind:** Wap
- **Dependencies**: 0
- **Dependants**: 0
- **Number of Files**: 76
- **Number of Files with Incidents**: 26
- **Lines of Code**: 2537
- **Estimated LOC to modify**: 695+ (at least 27.4% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["mvc_conversion.csproj"]
        MAIN["<b>⚙️&nbsp;mvc_conversion.csproj</b><br/><small>net48</small>"]
        click MAIN "#mvc_conversionmvc_conversioncsproj"
    end

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 684 | High - Require code changes |
| 🟡 Source Incompatible | 11 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 991 |  |
| ***Total APIs Analyzed*** | ***1686*** |  |

#### Project Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| ASP.NET Framework (System.Web) | 517 | 74.4% | Legacy ASP.NET Framework APIs for web applications (System.Web.*) that don't exist in ASP.NET Core due to architectural differences. ASP.NET Core represents a complete redesign of the web framework. Migrate to ASP.NET Core equivalents or consider System.Web.Adapters package for compatibility. |

