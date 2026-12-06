namespace Functions.API.Functions

open System.Threading.Tasks
open FsToolkit.ErrorHandling
open Functions.API.Shared
open Microsoft.AspNetCore.Http
open Microsoft.AspNetCore.Mvc
open Microsoft.Azure.Functions.Worker
open PaymentPlatform
open Domain

type UserFunctions(paymentPlatformFactory: HttpRequest -> IPaymentPlatformFactory) =
  [<Function("ListFriends")>]
  member this.ListFriends([<HttpTrigger("GET", Route = "users/me/friends")>] request: HttpRequest) : Task<IActionResult> =
    let handler (userId: UserId) =
      taskResult {
        let paymentPlatformFactory = paymentPlatformFactory request

        let! paymentPlatform =
          paymentPlatformFactory.Get(userId.Value |> PaymentPlatform.UserId)
          |> TaskResult.requireSome (RequestError.OperationError "Payment platform not found")

        return! paymentPlatform.ListFriends()
      }

    handler request.UserId
    |> Task.map (function
      | Ok receipt -> OkObjectResult receipt
      | Error(RequestError.OperationError e) -> BadRequestObjectResult(e)
      | Error(RequestError.Validation errors) -> BadRequestObjectResult(errors))