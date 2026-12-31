module Infra.Mappings

open Domain
open Shared.Api

type ReceiptListItemResponse with
  static member FromEntity(receipt: Entities.Receipt) =
    match receipt.Status with
    | Entities.ReceiptStatus.New ->
      ReceiptListItemResponse.New
        {
          Id = ReceiptId receipt.Id
          Date = receipt.Date
        }
    | Entities.ReceiptStatus.Parsed ->
      ReceiptListItemResponse.Parsed
        {
          Id = ReceiptId receipt.Id
          Date = receipt.Date
          Store = receipt.Store
        }
    | Entities.ReceiptStatus.Unparsed ->
      ReceiptListItemResponse.Unparsed
        {
          Id = ReceiptId receipt.Id
          Date = receipt.Date
        }