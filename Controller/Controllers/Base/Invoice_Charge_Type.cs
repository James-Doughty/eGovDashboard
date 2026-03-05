using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Invoice_Charge_Type : ControllerBase
	{
		private readonly ILogger<Invoice_Charge_Type> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IInvoice_Charge_Type __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Invoice_Charge_Type(ILogger<Invoice_Charge_Type> __logger,BusinessObjectLayer.IInvoice_Charge_Type __ref)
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
		[HttpPost, Route("[controller]/List")]
		public async Task<IActionResult> List(
		)
		{
			try
			{
				return Ok(await __ref.List(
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
