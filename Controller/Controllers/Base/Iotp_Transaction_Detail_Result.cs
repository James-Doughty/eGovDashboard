using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Iotp_Transaction_Detail_Result : ControllerBase
	{
		private readonly ILogger<Iotp_Transaction_Detail_Result> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IIotp_Transaction_Detail_Result __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Iotp_Transaction_Detail_Result(ILogger<Iotp_Transaction_Detail_Result> __logger,BusinessObjectLayer.IIotp_Transaction_Detail_Result __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="iotp_Transaction_Detail_Result_Search"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/By_Id")]
		public async Task<IActionResult> By_Id(
		[FromBody] Model.Iotp_Transaction_Detail_Result_Search iotp_Transaction_Detail_Result_Search
		)
		{
			try
			{
				return Ok(await __ref.By_Id(
				iotp_Transaction_Detail_Result_Search:iotp_Transaction_Detail_Result_Search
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
