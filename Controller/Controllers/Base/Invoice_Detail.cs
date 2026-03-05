using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Invoice_Detail : ControllerBase
	{
		private readonly ILogger<Invoice_Detail> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IInvoice_Detail __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Invoice_Detail(ILogger<Invoice_Detail> __logger,BusinessObjectLayer.IInvoice_Detail __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="invoice_Id"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Additional_Charges_By_Invoice_Id")]
		public async Task<IActionResult> Additional_Charges_By_Invoice_Id(
		[FromQuery] int? invoice_Id
		)
		{
			try
			{
				return Ok(await __ref.Additional_Charges_By_Invoice_Id(
				invoice_Id:invoice_Id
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
		/// <param name="invoice_Id"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/By_Invoice_Id")]
		public async Task<IActionResult> By_Invoice_Id(
		[FromQuery] int? invoice_Id
		)
		{
			try
			{
				return Ok(await __ref.By_Invoice_Id(
				invoice_Id:invoice_Id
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
		/// <param name="__data"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Save")]
		public async Task<IActionResult> Save(
		[FromBody] Model.Invoice_Detail? __data
		)
		{
			try
			{
				return Ok(await __ref.Save(
				__data:__data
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
		/// <param name="__data"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Delete")]
		public async Task<IActionResult> Delete(
		[FromBody] Model.Invoice_Detail? __data
		)
		{
			try
			{
				return Ok(await __ref.Delete(
				__data:__data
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
