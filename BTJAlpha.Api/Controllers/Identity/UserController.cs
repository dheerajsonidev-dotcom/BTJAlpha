using BTJAlpha.Application.Features.Users.Query.GetAll;
using BTJAlpha.Application.Features.Users.Query.GetById;
using Microsoft.AspNetCore.Mvc;

namespace BTJAlpha.Api.Controllers.Identity
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : BaseApiController<UserController>
    {
        //private readonly IUserService _userService;

        //public UserController(IUserService userService)
        //{
        //    _userService = userService;
        //}

        /// <summary>
        /// Get All User
        /// </summary>
        /// <returns>Status 200 OK</returns>
        [HttpPost("get-all")]
        public async Task<IActionResult> GetAll([FromBody]GetAllUserQuery getAll)
        {
            var users = await _mediator.Send(getAll);
            return Ok(users);
        }

        /// <summary>
        /// Get User By Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Status 200 OK</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {

            var user = await _mediator.Send(new GetByIdQuery { Id=id});
            return Ok(user);
        }

        ///// <summary>
        ///// Get User Roles By Id
        ///// </summary>
        ///// <param name="id"></param>
        ///// <returns>Status 200 OK</returns>
        //[MultiplePermissionAuthorize(Users.View, Users.All)]
        //[HttpGet("roles/{id}")]
        //public async Task<IActionResult> GetRolesAsync(string id)
        //{
        //    var userRoles = await _userService.GetRolesAsync(id);
        //    return Ok(userRoles);
        //}

        ///// <summary>
        ///// Register a User
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns>Status 200 OK</returns>
        //[AllowAnonymous]
        //[HttpPost]
        //public async Task<IActionResult> RegisterUser(RegisterRequest registerRequest)
        //{
        //    var result = await _userService.RegisterUser(registerRequest);
        //    return Ok(result);
        //}


        //[HttpPost("update-user")]
        //public async Task<IActionResult> UpdateUser(UpdateUserRequest userRequest)
        //{
        //    return Ok(await _userService.UpdateUser(userRequest));
        //}


        ///// <summary>
        ///// Confirm Email
        ///// </summary>
        ///// <param name="userId"></param>
        ///// <param name="code"></param>
        ///// <returns>Status 200 OK</returns>
        //[HttpGet("confirm-email")]
        //[AllowAnonymous]
        //public async Task<IActionResult> ConfirmEmailAsync([FromQuery] Guid userId, [FromQuery] string code)
        //{
        //    return Ok(await _userService.ConfirmEmailAsync(userId, code));
        //}


        ///// <summary>
        ///// Forgot Password
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns>Status 200 OK</returns>
        //[HttpPost("forgot-password")]
        //[AllowAnonymous]
        //public async Task<IActionResult> ForgotPasswordAsync(ForgotPasswordRequest request)
        //{
        //    var origin = Request.Headers["origin"];
        //    return Ok(await _userService.ForgotPasswordAsync(request, origin));
        //}

        ///// <summary>
        ///// Reset Password
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns>Status 200 OK</returns>
        //[HttpPost("reset-password")]
        //[AllowAnonymous]
        //public async Task<IActionResult> ResetPasswordAsync(ResetPasswordRequest request)
        //{
        //    return Ok(await _userService.ResetPasswordAsync(request));
        //}


        //[HttpGet("get-users")
        //public async Task<IActionResult> GetUsers()
        //{
        //    var resp = await _userService.GetUsers();
        //    return Ok(resp);
        //}

        //[HttpPut(ApiConstants.Update)]
        //public async Task<IActionResult> Update(UpdatePersonalDetailRequest request)
        //{
        //    var result = await _userService.UpdateUserDetail(request);
        //    return Ok(result);
        //}


        //[MultiplePermissionAuthorize(Users.Delete, Users.All)]
        //[HttpPost(ApiConstants.DeleteMany)]
        //public async Task<IActionResult> Delete(List<Guid> ids)
        //{
        //    var response = await _userService.DeleteMany(ids);
        //    return Ok(response);
        //}

    }
}
