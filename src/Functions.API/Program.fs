module Functions.API.Startup

#nowarn "20"

open System
open System.Reflection
open System.Text.Json
open System.Text.Json.Serialization
open Azure.Identity
open Domain
open Domain.Repos
open Domain.Settings
open Infra
open Microsoft.Azure.Functions.Worker
open Microsoft.Azure.Functions.Worker.Builder
open Microsoft.Azure.Functions.Worker.Middleware
open Microsoft.Extensions.Configuration
open Microsoft.Extensions.DependencyInjection
open Microsoft.Extensions.Hosting
open Microsoft.Extensions.Logging
open Microsoft.Extensions.Logging.ApplicationInsights
open Parser.OpenAI
open Shared

[<RequireQualifiedAccess>]
module KeyVault =
  [<Literal>]
  let KeyVaultName = "KeyVaultName"

type EnsureUserMiddleware() =
  interface IFunctionsWorkerMiddleware with
    member this.Invoke(context, next) =
      task {
        match context.GetHttpContext() |> Option.ofObj with
        | Some httpContext ->
          let userRepo = context.InstanceServices.GetRequiredService<IUserRepo>()

          match! userRepo.Get httpContext.Request.UserId with
          | Some _ -> ()
          | None -> do! userRepo.Save { Id = httpContext.Request.UserId }
        | None -> ()

        do! next.Invoke context
      }

let configureAppConfiguration (builder: FunctionsApplicationBuilder) =
  builder.Configuration.AddAzureKeyVault(
    Uri($"https://{builder.Configuration[KeyVault.KeyVaultName]}.vault.azure.net/"),
    DefaultAzureCredential()
  )

  builder.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly(), true)

  builder

let configureLogging (builder: FunctionsApplicationBuilder) =
  builder.Logging.AddFilter<ApplicationInsightsLoggerProvider>(String.Empty, LogLevel.Information)

  builder

let private configureFunctionsWebApp (builder: FunctionsApplicationBuilder) =
  builder.UseMiddleware<EnsureUserMiddleware>()

  builder.Services.Configure<JsonSerializerOptions>(fun opts -> JSON.FsharpOptions.AddToJsonSerializerOptions opts)

  builder

let private configureServices (builder: FunctionsApplicationBuilder) =
  let cfg, services = builder.Configuration, builder.Services

  services.AddApplicationInsightsTelemetryWorkerService()
  services.ConfigureFunctionsApplicationInsights()

  services |> Startup.addInfra cfg |> Startup.addOpenAIParser cfg

  services.Configure<ImageSettings>(cfg.GetRequiredSection ImageSettings.SectionName)
  services.Configure<KeycloakSettings>(cfg.GetRequiredSection KeycloakSettings.SectionName)

  services.AddMvcCore().AddJsonOptions(fun opts -> JSON.FsharpOptions.AddToJsonSerializerOptions opts.JsonSerializerOptions)

  builder

let builder =
  FunctionsApplication.CreateBuilder(Environment.GetCommandLineArgs() |> Array.tail).ConfigureFunctionsWebApplication()
  |> configureAppConfiguration
  |> configureFunctionsWebApp
  |> configureLogging
  |> configureServices

builder.Build().Run()