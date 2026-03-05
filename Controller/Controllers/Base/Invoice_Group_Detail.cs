using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Invoice_Group_Detail : ControllerBase
	{
		private readonly ILogger<Invoice_Group_Detail> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IInvoice_Group_Detail __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Invoice_Group_Detail(ILogger<Invoice_Group_Detail> __logger,BusinessObjectLayer.IInvoice_Group_Detail __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="invoice_Group_Id"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/By_Group_Id")]
		public async Task<IActionResult> By_Group_Id(
		[FromQuery] int? invoice_Group_Id
		)
		{
			try
			{
				return Ok(await __ref.By_Group_Id(
				invoice_Group_Id:invoice_Group_Id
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
		[FromBody] Model.Invoice_Group_Detail __data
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

	}
}
