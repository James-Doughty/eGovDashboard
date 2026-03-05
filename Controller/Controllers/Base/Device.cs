using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Device : ControllerBase
	{
		private readonly ILogger<Device> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IDevice __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Device(ILogger<Device> __logger,BusinessObjectLayer.IDevice __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/By_Id")]
		public async Task<IActionResult> By_Id(
		[FromQuery] int? id
		)
		{
			try
			{
				return Ok(await __ref.By_Id(
				id:id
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
		/// <param name="reference_Name"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/By_Reference_Name")]
		public async Task<IActionResult> By_Reference_Name(
		[FromQuery] string? reference_Name
		)
		{
			try
			{
				return Ok(await __ref.By_Reference_Name(
				reference_Name:reference_Name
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
		[FromBody] Model.Device __data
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
		/// <param name="id"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Delete")]
		public async Task<IActionResult> Delete(
		[FromQuery] int? id
		)
		{
			try
			{
				return Ok(await __ref.Delete(
				id:id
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
		/// <param name="accountTypeId"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Find_Devices")]
		public async Task<IActionResult> Find_Devices(
		[FromQuery] int? accountTypeId
		)
		{
			try
			{
				return Ok(await __ref.Find_Devices(
				accountTypeId:accountTypeId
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
		/// <param name="hsn"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Connect")]
		public async Task<IActionResult> Connect(
		[FromQuery] string? hsn
		)
		{
			try
			{
				return Ok(await __ref.Connect(
				hsn:hsn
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
		/// <param name="device_Disconnect"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Disconnect")]
		public async Task<IActionResult> Disconnect(
		[FromBody] Model.Disconnect? device_Disconnect
		)
		{
			try
			{
				return Ok(await __ref.Disconnect(
				device_Disconnect:device_Disconnect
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
		/// <param name="device_ping"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Ping")]
		public async Task<IActionResult> Ping(
		[FromBody] Model.Ping? device_ping
		)
		{
			try
			{
				return Ok(await __ref.Ping(
				device_ping:device_ping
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
		/// <param name="hsn"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/TerminalDetails")]
		public async Task<IActionResult> TerminalDetails(
		[FromQuery] string? hsn
		)
		{
			try
			{
				return Ok(await __ref.TerminalDetails(
				hsn:hsn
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
		/// <param name="device_Display"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Display")]
		public async Task<IActionResult> Display(
		[FromBody] Model.Display? device_Display
		)
		{
			try
			{
				return Ok(await __ref.Display(
				device_Display:device_Display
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
		/// <param name="device_Clear_Display"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Clear_Display")]
		public async Task<IActionResult> Clear_Display(
		[FromBody] Model.Clear_Display? device_Clear_Display
		)
		{
			try
			{
				return Ok(await __ref.Clear_Display(
				device_Clear_Display:device_Clear_Display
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
		/// <param name="device_Read_Card"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Read_Card")]
		public async Task<IActionResult> Read_Card(
		[FromBody] Model.Read_Card device_Read_Card
		)
		{
			try
			{
				return Ok(await __ref.Read_Card(
				device_Read_Card:device_Read_Card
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
		/// <param name="device_Read_Confirmation"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Read_Confirmation")]
		public async Task<IActionResult> Read_Confirmation(
		[FromBody] Model.Read_Confirmation? device_Read_Confirmation
		)
		{
			try
			{
				return Ok(await __ref.Read_Confirmation(
				device_Read_Confirmation:device_Read_Confirmation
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
		/// <param name="device_Read_Input"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Read_Input")]
		public async Task<IActionResult> Read_Input(
		[FromBody] Model.Read_Input? device_Read_Input
		)
		{
			try
			{
				return Ok(await __ref.Read_Input(
				device_Read_Input:device_Read_Input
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
		/// <param name="device_Read_Manual"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Read_Manual")]
		public async Task<IActionResult> Read_Manual(
		[FromBody] Model.Read_Manual device_Read_Manual
		)
		{
			try
			{
				return Ok(await __ref.Read_Manual(
				device_Read_Manual:device_Read_Manual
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
		/// <param name="device_Cancel"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Cancel")]
		public async Task<IActionResult> Cancel(
		[FromBody] Model.Cancel? device_Cancel
		)
		{
			try
			{
				return Ok(await __ref.Cancel(
				device_Cancel:device_Cancel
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
