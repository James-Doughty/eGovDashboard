using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Comment : ControllerBase
	{
		private readonly ILogger<Comment> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IComment __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Comment(ILogger<Comment> __logger,BusinessObjectLayer.IComment __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="request"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Save")]
		public async Task<IActionResult> Save(
		[FromBody] Model.CommentRequest request
		)
		{
			try
			{
				return Ok(await __ref.Save(
				request:request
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
		/// <param name="request"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Delete")]
		public async Task<IActionResult> Delete(
		[FromBody] Model.CommentRequest request
		)
		{
			try
			{
				return Ok(await __ref.Delete(
				request:request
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
