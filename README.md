# Forge.Wasm.BrowserStorages

**Browser storage. Made simple for .NET and Blazor.**

*One library. Two browser storages. Full control.*

[![NuGet](https://img.shields.io/nuget/v/Forge.Wasm.BrowserStorages?logo=nuget)](https://www.nuget.org/packages/Forge.Wasm.BrowserStorages)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Forge.Wasm.BrowserStorages?logo=nuget)](https://www.nuget.org/packages/Forge.Wasm.BrowserStorages)
[![.NET](https://img.shields.io/badge/.NET-8%20%7C%209%20%7C%2010%20%7C%2011-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![.NET Standard](https://img.shields.io/badge/.NET%20Standard-2.0-512BD4)](#supported-frameworks)
[![Blazor](https://img.shields.io/badge/Blazor-WebAssembly%20%7C%20Server-512BD4?logo=blazor)](#usage-blazor-webassembly)
[![Storage](https://img.shields.io/badge/Storage-LocalStorage%20%7C%20SessionStorage-blue)](#features)
[![API](https://img.shields.io/badge/API-Async%20%7C%20Sync-blue)](#storage-api)
[![System.Text.Json](https://img.shields.io/badge/JSON-System.Text.Json-blue)](#configuring-the-built-in-json-serialization-provider)
[![Newtonsoft.Json](https://img.shields.io/badge/JSON-Newtonsoft.Json-blue)](#using-newtonsoftjson)
[![License](https://img.shields.io/github/license/JZO001/Forge.Wasm.BrowserStorages)](https://github.com/JZO001/Forge.Wasm.BrowserStorages/blob/main/LICENSE)
[![GitHub Stars](https://img.shields.io/github/stars/JZO001/Forge.Wasm.BrowserStorages?style=flat&logo=github)](https://github.com/JZO001/Forge.Wasm.BrowserStorages/stargazers)
[![Maintenance](https://img.shields.io/badge/Maintenance-Active-brightgreen)](https://github.com/JZO001/Forge.Wasm.BrowserStorages/commits/main/)

Forge.Wasm.BrowserStorages is an open-source C# library providing strongly typed access to browser LocalStorage and SessionStorage in Blazor WebAssembly (WASM) and Blazor Server applications. It wraps JavaScript interop behind a .NET API, so developers can store and retrieve application state without writing custom JavaScript for routine storage operations.

## Features

- **LocalStorage and SessionStorage in one NuGet package** for persistent and session-scoped client-side storage.
- Blazor WebAssembly and interactive Blazor Server support.
- Asynchronous APIs for both hosting models and synchronous APIs for environments supporting `IJSInProcessRuntime`.
- Generic, strongly typed storage operations and raw string access.
- Automatic JSON serialization and deserialization with configurable `System.Text.Json` options.
- Optional Newtonsoft.Json integration and custom serialization providers.
- Dependency injection (DI) with scoped and optional singleton registrations, subject to hosting-model constraints.
- Multi-targeted .NET library distributed under the MIT license.

## Supported frameworks

| Target framework | Target framework moniker |
| --- | --- |
| .NET Standard 2.0 | `netstandard2.0` |
| .NET 8 | `net8.0` |
| .NET 9 | `net9.0` |
| .NET 10 | `net10.0` |
| .NET 11 | `net11.0` |

These are the library's target frameworks, not a guarantee that every hosting environment supports synchronous browser interop or that older framework versions remain supported by Microsoft.

## Looking for a Blazored.LocalStorage or Blazored.SessionStorage alternative?

Forge.Wasm.BrowserStorages offers an actively maintained, open-source alternative for developers seeking a replacement for [Blazored.LocalStorage](https://github.com/Blazored/LocalStorage) or [Blazored.SessionStorage](https://github.com/Blazored/SessionStorage). Both of those repositories were archived on December 26, 2025.

Instead of installing separate packages for local and session storage, you can use one library with a consistent .NET API, dependency injection, configurable JSON serialization and support for modern .NET versions, including .NET 10 and .NET 11.

This is a functional alternative, not a drop-in API replacement. When migrating, update service registrations and method calls, and verify compatibility with existing serialized values before using them in production.

## Installing

To install the package, add the following reference to your `.csproj` file, replacing `x.x.x` with the desired version from [NuGet](https://www.nuget.org/packages/Forge.Wasm.BrowserStorages):

```xml
<PackageReference Include="Forge.Wasm.BrowserStorages" Version="x.x.x" />
```

You can also install via the .NET CLI with the following command:

```bash
dotnet add package Forge.Wasm.BrowserStorages
```

In Visual Studio, you can also install the package using the built-in NuGet Package Manager.

## Setup

### Blazor WebAssembly

Register the storage services in `Program.cs`:

```csharp
public static async Task Main(string[] args)
{
    var builder = WebAssemblyHostBuilder.CreateDefault(args);
    builder.RootComponents.Add<App>("#app");

    builder.Services.AddForgeLocalStorage();
    builder.Services.AddForgeSessionStorage();

    await builder.Build().RunAsync();
}
```

These registrations expose both asynchronous and synchronous storage services. Synchronous access requires `IJSInProcessRuntime`. If you only need asynchronous access, or the hosting environment does not support in-process JavaScript interop, use the async-only registrations instead:

```csharp
builder.Services.AddForgeLocalStorageAsyncOnly();
builder.Services.AddForgeSessionStorageAsyncOnly();
```

### Blazor Server / Interactive Server

Register only the asynchronous storage services in `Program.cs`, before calling `builder.Build()`:

```csharp
builder.Services.AddForgeLocalStorageAsyncOnly();
builder.Services.AddForgeSessionStorageAsyncOnly();
```

For applications using the older `Startup.cs` pattern, register the same services in `ConfigureServices`:

```csharp
public void ConfigureServices(IServiceCollection services)
{
    services.AddForgeLocalStorageAsyncOnly();
    services.AddForgeSessionStorageAsyncOnly();
}
```

Blazor Server does not support synchronous JavaScript interop. Keep the default scoped service lifetime so browser storage operations use the appropriate circuit's JavaScript runtime.

### Registering services as singletons
For hosting environments where singleton registration is appropriate (such as standalone Blazor WebAssembly), the library also exposes the following registration methods:

```csharp
builder.Services.AddForgeLocalStorageAsSingleton();
builder.Services.AddForgeSessionStorageAsSingleton();
```

Or

```csharp
builder.Services.AddForgeLocalStorageAsyncOnlyAsSingleton();
builder.Services.AddForgeSessionStorageAsyncOnlyAsSingleton();
```

Prefer the default scoped registrations. Do not use singleton browser storage services in Blazor Server, where `IJSRuntime` is scoped to the circuit.


## Usage (Blazor WebAssembly)

### Asynchronous API (recommended)

Inject `ILocalStorageServiceAsync` and `ISessionStorageServiceAsync` in a Razor component. This example assumes standalone Blazor WebAssembly without prerendering.

```razor
@inject Forge.Wasm.BrowserStorages.Services.LocalStorage.ILocalStorageServiceAsync localStorage
@inject Forge.Wasm.BrowserStorages.Services.SessionStorage.ISessionStorageServiceAsync sessionStorage

@code {
    protected override async Task OnInitializedAsync()
    {
        await localStorage.SetAsync("Username", "johndoe");
        var usernameFromLocalStorage = await localStorage.GetAsync<string>("Username");

        await sessionStorage.SetAsync("Username", "johndoe");
        var usernameFromSessionStorage = await sessionStorage.GetAsync<string>("Username");
    }
}
```

### Synchronous API

If the runtime supports synchronous JavaScript interop (`IJSInProcessRuntime`), inject `ILocalStorageServiceSync` and `ISessionStorageServiceSync`. The default registrations (not the async-only registrations) are required.

```razor
@inject Forge.Wasm.BrowserStorages.Services.LocalStorage.ILocalStorageServiceSync localStorage
@inject Forge.Wasm.BrowserStorages.Services.SessionStorage.ISessionStorageServiceSync sessionStorage

@code {
    protected override void OnInitialized()
    {
        localStorage.Set("Username", "johndoe");
        var usernameFromLocalStorage = localStorage.Get<string>("Username");

        sessionStorage.Set("Username", "johndoe");
        var usernameFromSessionStorage = sessionStorage.Get<string>("Username");
    }
}
```

Prefer the asynchronous API for portability. A runtime check such as `jsRuntime is IJSInProcessRuntime` can identify in-process interop capability, but browser interop must also be available at the current component lifecycle stage.

## Usage (Blazor Server)

**Important:** JavaScript interop is unavailable during prerendering. In interactive Blazor Server (and prerendered Interactive WebAssembly components), perform browser storage access after interactive rendering begins, using `OnAfterRenderAsync`. The `firstRender` guard prevents repeated initialization on subsequent renders.

```razor
@inject Forge.Wasm.BrowserStorages.Services.LocalStorage.ILocalStorageServiceAsync localStorage
@inject Forge.Wasm.BrowserStorages.Services.SessionStorage.ISessionStorageServiceAsync sessionStorage

@code {
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender)
            return;

        // LocalStorage example
        await localStorage.SetAsync("Username", "john_doe");
        var usernameFromLocalStorage = await localStorage.GetAsync<string>("Username");

        // SessionStorage example
        await sessionStorage.SetAsync("Username", "john_doe");
        var usernameFromSessionStorage = await sessionStorage.GetAsync<string>("Username");
    }
}
```

If values loaded in `OnAfterRenderAsync` are used in the component's rendered UI, assign them to component state and call `StateHasChanged()` when appropriate. Browser storage requires an interactive component; static server-side rendering alone cannot access it.

## Storage API

The following low-level API methods are exposed:

- asynchronous via `ILocalStorageServiceAsync` | `ISessionStorageServiceAsync`:
  - ContainsKeyAsync()
  - ClearAsync()
  - GetAsync()
  - GetAsStringAsync()
  - LengthAsync()
  - KeyAsync()
  - RemoveAsync()
  - SetAsync()
  - SetAsStringAsync()

- synchronous via `ILocalStorageServiceSync` | `ISessionStorageServiceSync`:
  - ContainsKey()
  - Clear()
  - Get()
  - GetAsString()
  - Length()
  - Key()
  - Remove()
  - Set()
  - SetAsString()

**Note:** The generic LocalStorage and SessionStorage operations automatically serialize and deserialize values. `SetAsString`, `SetAsStringAsync`, `GetAsString` and `GetAsStringAsync` bypass the serialization provider and write or read raw strings directly.

LocalStorage persists across browser sessions until cleared, while SessionStorage is scoped to the browser tab and its page session. Both are accessible to JavaScript running in the same origin. Do not treat either as secure storage for passwords, secrets or sensitive tokens. Browser storage quotas and availability depend on the browser and its settings.

## Configuring the built-in JSON serialization provider
Configure the default `System.Text.Json` serialization provider when registering the storage services. The following example shows the default naming and case-insensitivity settings:

```csharp
using System.Text.Json;

// Inside Program.cs, before builder.Build():
builder.Services.AddForgeLocalStorage(config =>
{
    config.SerializeOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    config.DeserializeOptions.PropertyNameCaseInsensitive = true;
});

builder.Services.AddForgeSessionStorage(config =>
{
    config.SerializeOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    config.DeserializeOptions.PropertyNameCaseInsensitive = true;
});
```

For Blazor Server, use the corresponding async-only registration methods when configuring serialization.

## Using a custom JSON serialization provider
By default, the library uses `System.Text.Json`. To integrate a different JSON library, implement `Forge.Wasm.BrowserStorages.Serialization.LocalStorage.ISerializationProvider` and/or `Forge.Wasm.BrowserStorages.Serialization.SessionStorage.ISerializationProvider`.

To replace the default local storage serializer with a custom implementation in Blazor WebAssembly, register the storage service first and then replace its serialization provider:

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

builder.Services.AddForgeLocalStorage();
builder.Services.Replace(ServiceDescriptor.Scoped<Forge.Wasm.BrowserStorages.Serialization.LocalStorage.ISerializationProvider, CustomSerializer>());
```

### Using Newtonsoft.Json

An optional [Forge.Wasm.BrowserStorages.NewtonSoft.Json](https://github.com/JZO001/Forge.Wasm.BrowserStorages.NewtonSoft.Json) extension provides a Newtonsoft.Json serialization provider for both LocalStorage and SessionStorage.

```bash
dotnet add package Forge.Wasm.BrowserStorages.NewtonSoft.Json
```

After registering the core storage services, follow the extension's [setup instructions](https://github.com/JZO001/Forge.Wasm.BrowserStorages.NewtonSoft.Json#setup) to replace the default serializers.

## Related Forge projects

- [Forge.Yoda](https://github.com/JZO001/Forge.Yoda)
- [Forge.Security.Jwt.Service](https://github.com/JZO001/Forge.Security.Jwt.Service)
- [Forge.Security.Jwt.Service.Storage.SqlServer](https://github.com/JZO001/Forge.Security.Jwt.Service.Storage.SqlServer)
- [Forge.Security.Jwt.Client](https://github.com/JZO001/Forge.Security.Jwt.Client)
- [Forge.Security.Jwt.Client.Storage.Browser](https://github.com/JZO001/Forge.Security.Jwt.Client.Storage.Browser)
- [Forge.Wasm.BrowserStorages.NewtonSoft.Json](https://github.com/JZO001/Forge.Wasm.BrowserStorages.NewtonSoft.Json)

## License

Distributed under the [MIT license](https://github.com/JZO001/Forge.Wasm.BrowserStorages/blob/main/LICENSE).

## Support the Project

**Forge.Wasm.BrowserStorages** is developed and maintained independently and provided free of charge.

If this library saves you development time, helps your business, or makes your daily work easier, please consider giving the repository a ⭐ on GitHub.

- ⭐ [Star the repository on GitHub](https://github.com/JZO001/Forge.Wasm.BrowserStorages)
- 💬 Share your feedback and experiences
- 🐛 [Report bugs and suggest improvements](https://github.com/JZO001/Forge.Wasm.BrowserStorages/issues)
- 📢 Recommend the library to other developers
- ☕ Consider sponsoring its continued development using the Sponsor button on GitHub

Even a simple GitHub star is a meaningful way to say thank you.

**Open source is free to use, but it is not free to create and maintain.**
