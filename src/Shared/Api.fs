module Shared.Api

open System
open System.Net.Http
open System.Net.Http.Json
open System.Threading.Tasks
open Domain
open Microsoft.AspNetCore.WebUtilities

module CustomHeaders =
  [<Literal>]
  let UserId = "X-MS-CLIENT-PRINCIPAL-ID"

type ListReceiptsRequest = { Page: int; Size: int }

type NewReceiptListItemResponse = { Id: ReceiptId; Date: DateTime }

type ParsedReceiptListItemResponse =
  {
    Id: ReceiptId
    Store: string
    Date: DateTime
  }

type UnparsedReceiptListItemResponse = { Id: ReceiptId; Date: DateTime }

type ReceiptListItemResponse =
  | New of NewReceiptListItemResponse
  | Parsed of ParsedReceiptListItemResponse
  | Unparsed of UnparsedReceiptListItemResponse

  member this.Date =
     match this with
     | New receipt -> receipt.Date
     | Parsed receipt -> receipt.Date
     | Unparsed receipt -> receipt.Date

type ListReceiptsResponse = ReceiptListItemResponse list

type IApiClient =
  abstract ListReceipts: ListReceiptsRequest -> Task<ListReceiptsResponse>

type ApiClient(httpClientFactory: IHttpClientFactory) =
  let httpClient = httpClientFactory.CreateClient(nameof ApiClient)

  interface IApiClient with
    member this.ListReceipts(request) =
      task {
        let queryParams =
          dict
            [
              nameof request.Page, string request.Page
              nameof request.Size, string request.Size
            ]

        let path = QueryHelpers.AddQueryString("receipts", queryParams)

        return! httpClient.GetFromJsonAsync<ListReceiptsResponse>(path, JSON.SerializerOptions)
      }