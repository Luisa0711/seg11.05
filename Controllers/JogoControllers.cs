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

    public class JogoController : ControllerBase
    {
        private static List<Jogo> jogos = new List<Jogo>()
        {
            new Jogo { Id = 1, Nome = "Minecraft" },
            new Jogo { Id = 2, Nome = "Roblox" },
            new Jogo { Id = 3, Nome = "Pou" },
            new Jogo { Id = 4, Nome = "Free Fire" },
        };

        [HttpGet]
        public ActionResult<IEnumerable<Jogo>> Get()
        {
            return Ok(jogos);
        }

        [HttpGet("{id}")]
        public ActionResult<Jogo> Get(int id)
        {
            var jogo = jogos.FirstOrDefault(j => j.Id == id);

            if (jogo == null)
            {
                return NotFound("Jogo não encontrado");
            }

            return Ok(jogo);
        }

        [HttpPost]
        public ActionResult Post([FromBody] Jogo novoJogo)
        {
            jogos.Add(novoJogo);

            return Ok("Jogo cadastrado com sucesso");
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Jogo jogoAtualizado)
        {
            var jogo = jogos.FirstOrDefault(j => j.Id == id);

            if (jogo == null)
            {
                return NotFound("Jogo não encontrado");
            }

            jogo.Nome = jogoAtualizado.Nome;

            return Ok("Jogo atualizado com sucesso");
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var jogo = jogos.FirstOrDefault(j => j.Id == id);

            if (jogo == null)
            {
                return NotFound("Jogo não encontrado");
            }

            jogos.Remove(jogo);

            return Ok("Jogo removido com sucesso");
        }
    }
}

