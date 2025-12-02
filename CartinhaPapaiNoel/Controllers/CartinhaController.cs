using Microsoft.AspNetCore.Mvc;
using Projeto.Domain.Interfaces;
using Projeto.Domain.Entidades;
using CartinhaPapaiNoel.DTO.Request;
using static Projeto.Domain.Entidades.Cartinha;

namespace CartinhaPapaiNoel.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CartinhaController : Controller
    {
        private readonly ICartinhaService _cartinhaService;

        public CartinhaController(ICartinhaService cartinhaService)
        {
            _cartinhaService = cartinhaService;
        }

        [HttpPost("api/CartinhaController/adicionar")]
        public IActionResult Adicionar(NovaCartinhaRequest novaCartinhaRequest)
        {
            _cartinhaService.Adicionar(CartinhaFactory.NovaCartinha(novaCartinhaRequest.NomeDaCrianca, novaCartinhaRequest.IdadeDaCrianca, 
                novaCartinhaRequest.TextoCarta, novaCartinhaRequest.Rua, novaCartinhaRequest.Numero,
                novaCartinhaRequest.Bairro, novaCartinhaRequest.Cidade, novaCartinhaRequest.Estado,
                novaCartinhaRequest.CEP));


            return Ok("Cartinha adicionado com sucesso!");
        }

        [HttpGet("api/CartinhaController/obter_todos")]
        public IActionResult ObterTodos()
        {
            var ListaCartinha = _cartinhaService.ObterTodos();

            if (ListaCartinha is null) return NotFound("Nenhuma Cartinha foi encontrada.");
            return Ok(ListaCartinha);
        }
    }
}
