[<RequireQualifiedAccess>]
module Infra.Entities

open System
open Domain
open MongoDB.Bson
open MongoDB.Bson.Serialization.Attributes

[<CLIMutable>]
type User =
  {
    [<BsonId; BsonElement "_id"; BsonGuidRepresentation(GuidRepresentation.Standard)>]
    Id: Guid
  }

  static member FromDomain(user: Domain.User) = { Id = user.Id.Value }

  member this.ToDomain() : Domain.User = { Id = UserId this.Id }

[<CLIMutable>]
type Item =
  {
    Name: string
    Quantity: int
    Amount: decimal
  }

  static member FromDomain(item: Receipt.Item) =
    {
      Name = item.Name
      Quantity = item.Quantity
      Amount = item.Amount
    }

  member this.ToDomain() : Receipt.Item =
    {
      Name = this.Name
      Quantity = this.Quantity
      Amount = this.Amount
    }

[<CLIMutable>]
type Fee =
  {
    Name: string
    Amount: decimal
  }

  static member FromDomain(fee: Receipt.Fee) =
    { Name = fee.Type; Amount = fee.Amount }

  member this.ToDomain() : Receipt.Fee =
    {
      Type = this.Name
      Amount = this.Amount
    }

type ReceiptStatus =
  | New = 0
  | Parsed = 1
  | Unparsed = 2

[<CLIMutable; BsonIgnoreExtraElements>]
type Receipt =
  {
    [<BsonId; BsonElement "_id">]
    Id: string
    Store: string
    [<BsonGuidRepresentation(GuidRepresentation.Standard)>]
    UserId: Guid
    Date: DateTime
    FileName: string
    Items: Item seq | null
    Fees: Fee seq | null
    Status: ReceiptStatus
  }

  static member FromDomain(receipt: Domain.Receipt) =
    let newFromDomain (receipt: Receipt.New) =
      {
        Id = receipt.Id.Value
        Store = null
        UserId = receipt.UserId.Value
        Date = receipt.Date
        FileName = receipt.FileName
        Items = null
        Fees = null
        Status = ReceiptStatus.New
      }

    let parsedFromDomain (receipt: Receipt.Parsed) : Receipt =
      {
        Id = receipt.Id.Value
        Store = receipt.Store
        UserId = receipt.UserId.Value
        Date = receipt.Date
        FileName = receipt.FileName
        Items = receipt.Items |> List.map Item.FromDomain
        Fees = receipt.Fees |> List.map Fee.FromDomain
        Status = ReceiptStatus.Parsed
      }

    let unparsedFromDomain (receipt: Receipt.Unparsed) =
      {
        Id = receipt.Id.Value
        Store = null
        UserId = receipt.UserId.Value
        Date = receipt.Date
        FileName = receipt.FileName
        Items = null
        Fees = null
        Status = ReceiptStatus.Unparsed
      }

    match receipt with
    | New r -> newFromDomain r
    | Parsed r -> parsedFromDomain r
    | Unparsed unparsed -> unparsedFromDomain unparsed

  member this.ToDomain() : Domain.Receipt =
    match this.Status with
    | ReceiptStatus.Parsed ->
      Parsed
        {
          Id = ReceiptId this.Id
          Store = this.Store
          FileName = this.FileName
          UserId = UserId this.UserId
          Date = this.Date
          Items = this.Items |> Seq.map _.ToDomain() |> List.ofSeq
          Fees = this.Fees |> Seq.map _.ToDomain() |> List.ofSeq
        }
    | ReceiptStatus.New ->
      New
        {
          Id = ReceiptId this.Id
          FileName = this.FileName
          UserId = UserId this.UserId
          Date = this.Date
        }
    | ReceiptStatus.Unparsed ->
      Unparsed
        {
          Id = ReceiptId this.Id
          FileName = this.FileName
          UserId = UserId this.UserId
          Date = this.Date
        }

[<CLIMutable>]
type ParseReceiptRequest = { Id: string }