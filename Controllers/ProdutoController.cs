using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using segunda11._05.models;

namespace segunda11._05.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class ProdutoController : ControllerBase
    {
        private static List<Produto> produtos = new List<Produto>()
        {
            new Produto { Id = 1, Nome = "Notebook", Preco = 3500, Estoque = 150 },
            new Produto { Id = 2, Nome = "Mouse", Preco = 50, Estoque =  90},
            new Produto { Id = 3, Nome = "Teclado", Preco = 150, Estoque = 30 },
            new Produto { Id = 4, Nome = "Microfone", Preco = 450, Estoque = 20 },
            new Produto { Id = 5, Nome = "Mesa", Preco = 300, Estoque = 100}
        };

    
        [HttpGet]

        public ActionResult<IEnumerable<Produto>> Get()
        {
            return Ok(produtos);
        }


        [HttpGet("{id}")]

        public ActionResult<Produto> GetId(int id)
        {
            var produto = produtos.FirstOrDefault(x => x.Id == id);

            if (produto == null)
            {
                return NotFound();
            }

            return Ok(produto);
        }

    
        [HttpGet("Maior100")]

        public ActionResult<IEnumerable<Produto>> GetMaior100()
        {
            var lista = produtos.Where(x => x.Preco > 100).ToList();

            return Ok(lista);
        }

        [HttpGet("Pesquisar")]

        public ActionResult<IEnumerable<Produto>> Pesquisar(string nome)
        {
            var lista = produtos
                .Where(x => x.Nome.ToLower().Contains(nome.ToLower()))
                .ToList();

            return Ok(lista);
        }

        [HttpPost]

        public IActionResult Post(Produto produto)
        {
            produtos.Add(produto);

            return Ok();
        }

        [HttpPost("Created")]

        public IActionResult PostCreated(Produto produto)
        {
            produtos.Add(produto);

            return CreatedAtAction(
                nameof(GetId),
                new { id = produto.Id },
                produto
            );
        }

        [HttpPut("AlterarNome/{id}")]

        public IActionResult AlterarNome(int id, Produto novoProduto)
        {
            var produto = produtos.FirstOrDefault(x => x.Id == id);

            if (produto == null)
            {
                return NotFound();
            }

            produto.Nome = novoProduto.Nome;

            return NoContent();
        }

        [HttpPut("AlterarPreco/{id}")]

        public IActionResult AlterarPreco(int id, Produto novoProduto)
        {
            var produto = produtos.FirstOrDefault(x => x.Id == id);

            if (produto == null)
            {
                return NotFound();
            }

            produto.Preco = novoProduto.Preco;

            return NoContent();
        }

        [HttpPut("{id}")]

        public IActionResult Put(int id, Produto novoProduto)
        {
            var produto = produtos.FirstOrDefault(x => x.Id == id);

            if (produto == null)
            {
                return NotFound();
            }

            produto.Nome = novoProduto.Nome;
            produto.Preco = novoProduto.Preco;

            return NoContent();
        }

   
        [HttpPut("Estoque/{id}")]

        public IActionResult AlterarEstoque(int id, Produto novoProduto)
        {
            var produto = produtos.FirstOrDefault(x => x.Id == id);

            if (produto == null)
            {
                return NotFound();
            }

            produto.Estoque = novoProduto.Estoque;

            return NoContent();
        }


        [HttpDelete("{id}")]

        public IActionResult Delete(int id)
        {
            var produto = produtos.FirstOrDefault(x => x.Id == id);

            if (produto == null)
            {
                return NotFound();
            }

            produtos.Remove(produto);

            return NoContent();
        }
    }
}