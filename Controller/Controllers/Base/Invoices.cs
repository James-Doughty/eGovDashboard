using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Invoices : ControllerBase
	{
		private readonly ILogger<Invoices> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IInvoices __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Invoices(ILogger<Invoices> __logger,BusinessObjectLayer.IInvoices __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="billing_Year"></param>
		/// <param name="billing_Month"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/By_Year_Month")]
		public async Task<IActionResult> By_Year_Month(
		[FromQuery] int? billing_Year,
		[FromQuery] int? billing_Month
		)
		{
			try
			{
				return Ok(await __ref.By_Year_Month(
				billing_Year:billing_Year,
				billing_Month:billing_Month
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
