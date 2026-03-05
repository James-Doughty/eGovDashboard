using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class GridTerminal : ControllerBase
	{
		private readonly ILogger<GridTerminal> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IGridTerminal __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public GridTerminal(ILogger<GridTerminal> __logger,BusinessObjectLayer.IGridTerminal __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="gridTerminal_Search"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Search")]
		public async Task<IActionResult> Search(
		[FromBody] Model.GridTerminal_Search gridTerminal_Search
		)
		{
			try
			{
				return Ok(await __ref.Search(
				gridTerminal_Search:gridTerminal_Search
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
