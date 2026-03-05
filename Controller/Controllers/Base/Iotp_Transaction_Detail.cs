using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Iotp_Transaction_Detail : ControllerBase
	{
		private readonly ILogger<Iotp_Transaction_Detail> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IIotp_Transaction_Detail __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Iotp_Transaction_Detail(ILogger<Iotp_Transaction_Detail> __logger,BusinessObjectLayer.IIotp_Transaction_Detail __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="user_id"></param>
		/// <param name="iotp_Transaction_Id"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/By_Id")]
		public async Task<IActionResult> By_Id(
		[FromQuery] int? user_id,
		[FromQuery] int? iotp_Transaction_Id
		)
		{
			try
			{
				return Ok(await __ref.By_Id(
				user_id:user_id,
				iotp_Transaction_Id:iotp_Transaction_Id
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
