using PedidosApp.Shared;
using ApiPedidos.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiPedidos.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	[Authorize]
	public class PessoasController : ControllerBase
	{
		private readonly IPessoaService _service;

		public PessoasController(IPessoaService service)
		{
			_service = service;
		}

		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			var pessoas = await _service.GetAllAsync();
			return Ok(pessoas);
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetById(int id)
		{
			var pessoa = await _service.GetByIdAsync(id);

			if (pessoa == null)
			{
				return NotFound();
			}

			return Ok(pessoa);
		}

		[HttpPost]
		public async Task<IActionResult> Add(Pessoa pessoa)
		{
			try
			{
				var nova = await _service.CreateAsync(pessoa);
				return Created($"api/pessoas/{nova.Id}", nova);
			}
			catch (Exception ex)
			{
				return BadRequest(new { message = ex.Message });
			}
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> Update(int id, Pessoa pessoa)
		{
			if (id != pessoa.Id)
			{
				return BadRequest(new { message = "Id inválido." });
			}

			try
			{
				var atualizada = await _service.UpdateAsync(pessoa);
				return Ok(atualizada);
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
