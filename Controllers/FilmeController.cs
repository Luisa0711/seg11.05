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
    public class FilmeController : ControllerBase
    {
        private static List<Filme> filmes = new List<Filme>()
        {
            new Filme { Id = 1, Nome = "Vingadores", Genero = "Ação" },
            new Filme { Id = 2, Nome = "Toy Story", Genero = "Animação" },
            new Filme { Id = 3, Nome = "Questão e tempo", Genero = "Romance" },
            new Filme { Id = 4, Nome = "Bob esponja", Genero = "Animação" }
        };

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(filmes);
        }

        [HttpPost]
        public IActionResult Post(Filme filme)
        {
            filmes.Add(filme);

            return Ok();
        }


        [HttpPut("{id}")]
        public IActionResult Put(int id, Filme novoFilme)
        {
            var filme = filmes.FirstOrDefault(x => x.Id == id);

            if (filme == null)
            {
                return NotFound();
            }

            filme.Nome = novoFilme.Nome;
            filme.Genero = novoFilme.Genero;

            return NoContent();
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var filme = filmes.FirstOrDefault(x => x.Id == id);

            if (filme == null)
            {
                return NotFound();
            }

            filmes.Remove(filme);

            return NoContent();
        }
    }
}