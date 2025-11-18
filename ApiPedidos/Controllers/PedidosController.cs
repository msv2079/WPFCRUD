using PedidosApp.Shared;
using ApiPedidos.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiPedidos.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	[Authorize]
	public class PedidosController : ControllerBase
	{
		private readonly IPedidoService _service;

		public PedidosController(IPedidoService service)
		{
			_service = service;
		}

		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			var lista = await _service.GetAllAsync();
			return Ok(lista);
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetById(int id)
		{
			var pedido = await _service.GetByIdAsync(id);

			if (pedido == null)
			{
				return NotFound();
			}

			return Ok(pedido);
		}

		[HttpPost]
		public async Task<IActionResult> Add(Pedido pedido)
		{
			try
			{
				var novo = await _service.CreateAsync(pedido);
				return Created($"api/pedidos/{novo.Id}", novo);
			}
			catch (Exception ex)
			{
				return BadRequest(new { message = ex.Message });
			}
		}

		[HttpPut("{id}/status")]
		public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
		{
			try
			{
				await _service.UpdateStatusAsync(id, status);
				return Ok();
			}
			catch (Exception ex)
			{
				return BadRequest(new { message = ex.Message });
			}
		}
	}
}
