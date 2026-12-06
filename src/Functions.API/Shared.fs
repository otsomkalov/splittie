module Functions.API.Shared

open Microsoft.Extensions.Logging
open PaymentPlatform
open PaymentPlatform.Splitwise
open Splitwise.Clients
open System.Net.Http
open System.Net.Http.Headers
open System.Net.Http.Json
open System.Text.Json.Serialization
open Domain
open FsToolkit.ErrorHandling
open Microsoft.AspNetCore.Http
open Microsoft.Extensions.Options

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
  member this.UserId = this.Headers["X-MS-CLIENT-PRINCIPAL-ID"] |> string |> UserId

type SpltwisePaymentPlatformFactory
  (
    keycloakOptions: IOptions<KeycloakSettings>,
    httpClientFactory: IHttpClientFactory,
    logger: ILogger<SpltwisePaymentPlatformFactory>,
    request: HttpRequest
  ) =
  let keycloakSettings = keycloakOptions.Value

  let httpClient =
    httpClientFactory.CreateClient(nameof SpltwisePaymentPlatformFactory)

  interface IPaymentPlatformFactory with
    member this.Get _ =
      taskOption {
        let! accessToken =
          match request.Headers.Authorization |> string with
          | token when token.StartsWith "Bearer " -> Some(token.Substring 7)
          | _ -> None

        use splitwiseTokenRequest =
          new HttpRequestMessage(HttpMethod.Get, $"realms/{keycloakSettings.Realm}/broker/{keycloakSettings.Broker}/token")

        splitwiseTokenRequest.Headers.Authorization <- AuthenticationHeaderValue("Bearer", accessToken)

        try
          use! splitwiseTokenResponse = httpClient.SendAsync(splitwiseTokenRequest)

          let! splitwiseToken =
            splitwiseTokenResponse.Content.ReadFromJsonAsync<TokenResponse>()
            |> Task.map Option.ofObj

          let splitwiseClient = SplitwiseClient(splitwiseToken.AccessToken)

          return SplitwisePaymentPlatform splitwiseClient :> IPaymentPlatform
        with e ->
          logger.LogError(e, "Error during building Splitwise client using Keycloak")

          return! None
      }

let splitwisePaymentPlatformFactory keycloakOptions httpClientFactory logger =
  fun request -> SpltwisePaymentPlatformFactory(keycloakOptions, httpClientFactory, logger, request) :> IPaymentPlatformFactory