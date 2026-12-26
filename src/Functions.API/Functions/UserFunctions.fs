namespace Functions.API.Functions

open System.Threading.Tasks
open Domain.Repos
open FsToolkit.ErrorHandling
open Functions.API.Shared
open Microsoft.AspNetCore.Http
open Microsoft.AspNetCore.Mvc
open Microsoft.Azure.Functions.Worker

type UserFunctions(userRepo: IUserRepo) =
  [<Function("GetCurrentUser")>]
  member this.GetCurrentUser([<HttpTrigger("get", Route = "users/current")>] request: HttpRequest, id: string) : Task<IActionResult> =
    userRepo.Get request.UserId
    |> Task.map (function
      | Some u -> OkObjectResult u
      | None -> NotFoundResult())