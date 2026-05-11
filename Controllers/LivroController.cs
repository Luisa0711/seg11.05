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

        [HttpPost]

        public ActionResult Post([FromBody] Livro novoLivro)
        {
            livros.Add(novoLivro);

            return Ok("Livro adicionado com sucesso");
        }
    }
}
