# SparkPostFun

SparkPostFun is a functional-style C# library built on .NET 10 and [LanguageExt](https://github.com/louthy/language-ext) v5 for the [SparkPost API](https://developers.sparkpost.com/api/).

## Features
- All client calls return `Eff<SparkPostEnvironment, Either<TError, TResponse>>` (lazy, composable effect).
- Invalid states are unrepresentable — required fields are enforced by request constructors.
- Immutable record-based request and response models.
- HTTP/API failures are returned as `Left(TError)` (with `StatusCode` and `RawContent` for non-JSON errors).
- Cancellation tokens from LanguageExt `EnvIO` are threaded directly into `HttpClient.SendAsync` and response reading.
- First-class subaccount support via `WithSubaccount(int)` and `WithPrimaryAccount()`.

## Installation
To install via NuGet, run:
```sh
dotnet add package SparkPostFun
```

## Usage

```csharp
using System.Collections.Generic;
using System.Net.Http;
using LanguageExt;
using SparkPostFun;
using SparkPostFun.Sending;

using var httpClient = new HttpClient();
var env = SparkPostEnvironmentExtension.InitializeEnvironment(httpClient, apiKey);

var content = new StoredTemplateContent("black_friday")
{
    UseDraftTemplate = true
};

var recipient = new Recipient(new Address("wilma@flintstone.com") { Name = "Wilma Flintstone" })
{
    SubstitutionData = new Dictionary<string, object>
    {
        ["first_name"] = "Wilma",
        ["last_name"] = "Flintstone"
    }
};

var transmission = TransmissionExtensions.CreateTransmissionRequest(recipient, content)
    .WithSubstitutionData(new Dictionary<string, object> { ["discount"] = "25%" });

var effect = TransmissionExtensions.CreateTransmission(transmission);

// Captures unexpected exceptions and cancellation in Fin<T>
var fin = await effect.RunAsync(env);

fin.Match(
    Succ: either => either.Match(
        Right: success => ...,
        Left: error => ...),
    Fail: ex => ...);

// Or, if you want unexpected exceptions (network errors, cancellation) to throw:
var response = await effect.RunUnsafeAsync(env);
```

### Cancellation & Subaccounts

```csharp
// Pass a CancellationToken through EnvIO
var envIO = EnvIO.New(token: cancellationToken);
var fin = await effect.RunAsync(env, envIO);

// Send requests on behalf of a subaccount (shares the underlying HttpClient)
var subaccountEnv = env.WithSubaccount(123);
var subaccountResult = await TemplateExtensions.ListTemplates().RunAsync(subaccountEnv, envIO);
```

## Running Tests

Tests use xUnit v3 on Microsoft.Testing.Platform (`global.json`). Live SparkPost API tests are tagged with `[Trait("Category", "Live")]` and require a `SparkPost:ApiKey` in user secrets.

```sh
# Run unit tests (no SparkPost API key required)
dotnet test --solution src/SparkPostFun.slnx -- --filter-not-trait "Category=Live"

# Run live API tests (requires configured user secrets)
dotnet test --solution src/SparkPostFun.slnx -- --filter-trait "Category=Live"
```
