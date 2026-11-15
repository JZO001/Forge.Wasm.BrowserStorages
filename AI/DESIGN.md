# Design

## The parts

| File / folder | Namespace | Role |
| --- | --- | --- |
| `Services/` | `….Services`, `….Services.LocalStorage`, `….Services.SessionStorage` | The services consumers inject (`ILocalStorageServiceAsync`, `ILocalStorageServiceSync`, the session ones), their options and registration (`AddForgeLocalStorage` …), the change events |
| `Storage/` | `….Storage.*` | The storage providers over `IJSRuntime` / `IJSInProcessRuntime` |
| `Serialization/` | `….Serialization.*` | `ISerializationProvider` for each storage; the default System.Text.Json serializer and its options; `TimespanJsonConverter` |

## The targets

| Target | Package references |
| --- | --- |
| `netstandard2.0` | `Microsoft.AspNetCore.Components.Web` 3.1.32 |
| `net8.0` | `Microsoft.AspNetCore.Components.Web` 8.0.0 |
| `net9.0` | `Microsoft.AspNetCore.Components.Web` 9.0.0 |
| `net10.0` | `Microsoft.AspNetCore.Components.Web` 10.0.0 |
| `net11.0` | `Microsoft.AspNetCore.Components.Web` 11.0.0 (added on 2026-11-15) |

No other dependency.

## The build and the package

- SDK: `Microsoft.NET.Sdk.Razor`. `SignAssembly` with `..\.Documents\Forge.snk`.
- `GenerateDocumentationFile`: each target writes its own `Forge.Wasm.BrowserStorages.xml` under
  `obj/<configuration>/<target>/`, and the build copies it next to the assembly (since 2026-11-15; before, one
  `DocumentationFile` in the project folder served every target).
- `GeneratePackageOnBuild` for Release (in every configuration until 2026-11-15); `PackageOutputPath` is
  `..\.Documents\`.
- The package holds `lib/<target>/Forge.Wasm.BrowserStorages.dll` and `.xml` for every target, and at its root `LICENSE`
  (the license is stated as `PackageLicenseExpression` `MIT` since 2026-11-15; the file is still packed), `README.md`
  (`PackageReadmeFile`) and `logo.png` (`PackageIcon`, from 2026-11-15).
- `NoWarn` BL0016: the analyzer of the 11.0 ASP.NET Core packages asks for a `try`/`catch` around each JS interop call;
  the library lets these exceptions reach its caller, as on the earlier targets (2026-11-15).
- The post-build copy (`xcopy` of the `.dll`, `.pdb`, `.xml` to `$(SolutionDir).Output\<target>\`) is commented out in
  the project file (Zoltán, 2026-11-15).
- The `Scc*` properties (`SAK`) and the `.vspscc` file belong to the TFS binding of the solution.

## Why each choice was made

- **One package version of the framework libraries per target:** the same pattern as in `Forge.Next.Shared`, where the
  reason is recorded: the package does not force a newer framework package on a consumer than its framework's own.
- **Strong naming:** the seven packages of the solution are signed with the same key, so the assemblies have a stable
  identity. Until 2026-11-15 the projects named the password-protected `Forge.pfx`, which only Visual Studio's MSBuild
  can sign with; since then its key pair as `Forge.snk`, which `dotnet build` can use too.
- **Razor SDK:** the project uses `Microsoft.NET.Sdk.Razor`, though it has no `.razor` file and no `wwwroot`.
- **Sync and async services:** the synchronous ones need `IJSInProcessRuntime` (WebAssembly); the `…AsyncOnly`
  registrations leave them out where it is missing (README).
