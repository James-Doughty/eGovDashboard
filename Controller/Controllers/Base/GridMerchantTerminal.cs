using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class GridMerchantTerminal : ControllerBase
	{
		private readonly ILogger<GridMerchantTerminal> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IGridMerchantTerminal __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public GridMerchantTerminal(ILogger<GridMerchantTerminal> __logger,BusinessObjectLayer.IGridMerchantTerminal __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="gridTransactionResults_Search"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Search")]
		public async Task<IActionResult> Search(
		[FromBody] Model.GridMerchantTerminal_Search gridTransactionResults_Search
		)
		{
			try
			{
				return Ok(await __ref.Search(
				gridTransactionResults_Search:gridTransactionResults_Search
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
