using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class RefreshToken : ControllerBase
	{
		private readonly ILogger<RefreshToken> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.Security.IRefreshToken __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public RefreshToken(ILogger<RefreshToken> __logger,BusinessObjectLayer.Security.IRefreshToken __ref)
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
		[HttpPost, Route("[controller]/Generate")]
		public async Task<IActionResult> Generate(
		)
		{
			try
			{
				return Ok(await __ref.Generate(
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
