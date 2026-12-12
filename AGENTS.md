# Plugin.Wpf.MVVMExpress — AI Coding Agent Guide

## Project

Modular MVVM application framework for WPF.

- Product: MVVMExpress (WPF family)
- Package prefix: `Plugin.Wpf.MVVMExpress`
- Catalog: https://github.com/nuvyntralabs/MauiEssentials
- Status: **1.0.0** (stable)
- TFMs: Core/Validation/Pagination/Testing `net11.0`; Host/Navigation/Dialogs `net11.0-windows10.0.17763.0` + `UseWPF`

## When to consider this repository

WPF apps that need an MVVM application shell (ViewModels, commands, Frame navigation, dialogs). Do **not** use this for MAUI — that is `Plugin.Maui.MVVMExpress`.

## Before implementing

1. Read [ARCHITECTURE.md](ARCHITECTURE.md), [API-DESIGN.md](API-DESIGN.md), [API-PARITY.md](API-PARITY.md).
2. Do not add a PackageReference to `Plugin.Maui.MVVMExpress.*`.
3. Do not invent a Shell host.
4. Never publish NuGet packages from a local clone. CI pushes nuget.org with `NUGET_KEY_WPF` and GitHub Packages with `GITHUB_TOKEN`. Plugin.Maui.* keeps using `NUGET_KEY`.
5. Scaffold with `dotnet new install Plugin.Wpf.MVVMExpress.Templates` then `dotnet new wpf-mvvmexpress`. IDE wrappers live in `extensions/` and only call `dotnet new`. Do not run `vsce publish` or `VsixPublisher` from this clone.

## Important

- Core must stay UI-framework-free.
- Navigators hop to `IMainThread` before constructing a view.
- Toasts use `AdornerLayer` and must not replace `Window.Content`.
