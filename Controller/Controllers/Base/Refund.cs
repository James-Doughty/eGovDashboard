using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Refund : ControllerBase
	{
		private readonly ILogger<Refund> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IRefund __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Refund(ILogger<Refund> __logger,BusinessObjectLayer.IRefund __ref)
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
		[HttpPost, Route("[controller]/Process")]
		public async Task<IActionResult> Process(
		[FromBody] Model.RefundRequests request
		)
		{
			try
			{
				return Ok(await __ref.Process(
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
		[HttpPost, Route("[controller]/Cancel")]
		public async Task<IActionResult> Cancel(
		[FromBody] Model.RefundCancelRequest request
		)
		{
			try
			{
				return Ok(await __ref.Cancel(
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
