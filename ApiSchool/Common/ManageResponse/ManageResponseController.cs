using Infrastructure.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiSchool.Common.ManageResponse
{
    public class ManageResponseController : ControllerBase
    {
        public ActionResult<Response<T>> Evaluate<T>(Response<T> response) where T : class
        {
            return response.Errors != null && response.Errors.Any() ? BadRequest(response) : Ok(response);
        }
    }
}
