using PedidosApp.Shared;
using ApiPedidos.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiPedidos.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	[Authorize]
	public class ProdutosController : ControllerBase
	{
		private readonly IProdutoService _service;

		public ProdutosController(IProdutoService service)
		{
			_service = service;
		}

		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			var produtos = await _service.GetAllAsync();
			return Ok(produtos);
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetById(int id)
		{
			var produto = await _service.GetByIdAsync(id);

			if (produto == null)
			{
				return NotFound();
			}

			return Ok(produto);
		}

		[HttpPost]
		public async Task<IActionResult> Add(Produto produto)
		{
			try
			{
				var novo = await _service.CreateAsync(produto);
				return Created($"api/produtos/{novo.Id}", novo);
			}
			catch (Exception ex)
			{
				return BadRequest(new { message = ex.Message });
			}
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> Update(int id, Produto produto)
		{
			if (id != produto.Id)
			{
				return BadRequest(new { message = "Id inválido." });
			}

			try
			{
				var atualizado = await _service.UpdateAsync(produto);
				return Ok(atualizado);
			}
			catch (Exception ex)
			{
				return BadRequest(new { message = ex.Message });
			}
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> Delete(int id)
		{
			try
			{
				await _service.DeleteAsync(id);
				return NoContent();
			}
			catch (Exception ex)
			{
				return BadRequest(new { message = ex.Message });
			}
		}
	}
}
