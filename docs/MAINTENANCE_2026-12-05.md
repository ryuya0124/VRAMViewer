# Maintenance — 2026-12-05 / v1.0.1

VRAM Viewer remains a WinUI 3 portable application on .NET 11. Updated official packages to Windows App SDK 2.7.0, Windows SDK BuildTools 10.0.28000.3231, WebView2 1.0.4370.26 and BuildTools.MSIX 1.7.261119100. MachineLearning stays at 2.5.96 because the official WindowsAppSDK.ML 2.7.0 target requires that exact version; the newer standalone 2.6.93 package is incompatible with this SDK graph. No third-party package was modified.

## Fixes

- Process rows now notify only the display properties whose values changed. Unchanged snapshots and repeated assignment of the same icon no longer invalidate the whole row at every refresh.
- Process identity changes explicitly invalidate an old icon and notify the relevant name/icon bindings.
- NVML still loads only from trusted absolute driver paths. Dependent DLL searches now explicitly use System32 and the loaded library's directory as well.

## Validation

Two new row-notification checks failed before the changes. Six core regression checks and three live hardware checks passed after the fixes (9 total). Live checks confirmed separate NVIDIA GeForce RTX 5080 and AMD Radeon Graphics totals, stable handle count over 20 counter refreshes (502 to 502), and NVML loaded from System32/NVIDIA DriverStore. This is a counter-service check, not a UI performance benchmark.

The self-contained Release build started successfully and displayed NVIDIA NVML dedicated memory, Windows shared memory and the process list. NuGet vulnerability auditing includes transitive dependencies.
