using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class User_Account : ControllerBase
	{
		private readonly ILogger<User_Account> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.UserManagement.IUser_Account __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public User_Account(ILogger<User_Account> __logger,BusinessObjectLayer.UserManagement.IUser_Account __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Current")]
		public async Task<IActionResult> Current(
		)
		{
			try
			{
				return Ok(await __ref.Current(
				));
			}
			catch(Exception ex)
			{
				__logger.LogError(ex,"An error occurred while processing the request.");
				return StatusCode(500, "An error occurred.");
			}
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="user_Account"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Captcha")]
		[HttpPost, Route("[controller]/Sign_Up")]
		public async Task<IActionResult> Sign_Up(
		[FromBody] Model.User_Account user_Account
		)
		{
			try
			{
				return Ok(await __ref.Sign_Up(
				user_Account:user_Account
				));
			}
			catch(Exception ex)
			{
				__logger.LogError(ex,"An error occurred while processing the request.");
				return StatusCode(500, "An error occurred.");
			}
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="user_Account"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/By_Id")]
		public async Task<IActionResult> By_Id(
		[FromBody] Model.User_Account user_Account
		)
		{
			try
			{
				return Ok(await __ref.By_Id(
				user_Account:user_Account
				));
			}
			catch(Exception ex)
			{
				__logger.LogError(ex,"An error occurred while processing the request.");
				return StatusCode(500, "An error occurred.");
			}
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="password"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Update_Password")]
		public async Task<IActionResult> Update_Password(
		[FromQuery] string password
		)
		{
			try
			{
				return Ok(await __ref.Update_Password(
				password:password
				));
			}
			catch(Exception ex)
			{
				__logger.LogError(ex,"An error occurred while processing the request.");
				return StatusCode(500, "An error occurred.");
			}
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="user_Account"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Save")]
		public async Task<IActionResult> Save(
		[FromBody] Model.User_Account user_Account
		)
		{
			try
			{
				return Ok(await __ref.Save(
				user_Account:user_Account
				));
			}
			catch(Exception ex)
			{
				__logger.LogError(ex,"An error occurred while processing the request.");
				return StatusCode(500, "An error occurred.");
			}
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="user_Account"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer,Captcha")]
		[HttpPost, Route("[controller]/Reset_Password")]
		public async Task<IActionResult> Reset_Password(
		[FromBody] Model.Password_Reset user_Account
		)
		{
			try
			{
				return Ok(await __ref.Reset_Password(
				user_Account:user_Account
				));
			}
			catch(Exception ex)
			{
				__logger.LogError(ex,"An error occurred while processing the request.");
				return StatusCode(500, "An error occurred.");
			}
		}

	}
}
