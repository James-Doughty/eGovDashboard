using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Dispute : ControllerBase
	{
		private readonly ILogger<Dispute> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IDispute __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Dispute(ILogger<Dispute> __logger,BusinessObjectLayer.IDispute __ref)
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
		[HttpPost, Route("[controller]/Cancel")]
		public async Task<IActionResult> Cancel(
		[FromBody] Model.DisputeCancelRequest request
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
