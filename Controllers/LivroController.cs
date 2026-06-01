using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using segunda11._05.models;

namespace segunda11._05.Controllers
{
     [ApiController]
    [Route("api/[controller]")]
    public class LivroController : ControllerBase
    {
        private static List<Livro> livros = new List<Livro>()
        {
            new Livro { Id = 1, Titulo = "Quata asa" },
            new Livro { Id = 2, Titulo = "Noiva" },
            new Livro { Id = 3, Titulo = "Jantar secreto" },
            new Livro { Id = 4, Titulo = "Coraline" },
        };

 
        [HttpGet]
        public ActionResult<IEnumerable<Livro>> Get()
        {
            return Ok(livros);
        }


        [HttpGet("{id}")]
        public ActionResult<Livro> Get(int id)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);

            if (livro == null)
            {
                return NotFound("Livro não encontrado");
            }

            return Ok(livro);
        }


        [HttpPost]
        public ActionResult Post([FromBody] Livro novoLivro)
        {
            livros.Add(novoLivro);

            return Ok("Livro cadastrado com sucesso");
        }

    
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Livro livroAtualizado)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);

            if (livro == null)
            {
                return NotFound("Livro não encontrado");
            }

            livro.Titulo = livroAtualizado.Titulo;

            return Ok("Livro atualizado com sucesso");
        }

 
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);

            if (livro == null)
            {
                return NotFound("Livro não encontrado");
            }

            livros.Remove(livro);

            return Ok("Livro removido com sucesso");
        }


        [HttpDelete]
        public ActionResult DeleteAll()
        {
            livros.Clear();

            return Ok("Todos os livros foram removidos");
        }
    }
}
