using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Grid_Invoice_Group : ControllerBase
	{
		private readonly ILogger<Grid_Invoice_Group> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IGrid_Invoice_Group __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Grid_Invoice_Group(ILogger<Grid_Invoice_Group> __logger,BusinessObjectLayer.IGrid_Invoice_Group __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="name"></param>
		/// <param name="invoice_Group_Id"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/grid_Invoice_Group")]
		public async Task<IActionResult> grid_Invoice_Group(
		[FromQuery] string? name,
		[FromQuery] int? invoice_Group_Id
		)
		{
			try
			{
				return Ok(await __ref.grid_Invoice_Group(
				name:name,
				invoice_Group_Id:invoice_Group_Id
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
