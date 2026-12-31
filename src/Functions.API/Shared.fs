module Functions.API.Shared

open System
open System.Text.Json.Serialization
open Domain
open Microsoft.AspNetCore.Http
open Shared.Api

type ValidationError = { Member: string; Error: string }

type RequestError<'a> =
  | Validation of ValidationError list
  | OperationError of 'a

[<CLIMutable>]
type KeycloakSettings =
  {
    Domain: string
    Realm: string
    Broker: string
  }

  static member SectionName = "Keycloak"

[<CLIMutable>]
type TokenResponse =
  {
    [<JsonPropertyName "access_token">]
    AccessToken: string
  }

type HttpRequest with
  member this.UserId = this.Headers[CustomHeaders.UserId] |> Guid.Parse |> UserId