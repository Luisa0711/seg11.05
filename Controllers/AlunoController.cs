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

    public class AlunoController : ControllerBase
    {
        private static List<Aluno> alunos = new List<Aluno>()
        {
            new Aluno { Id = 1, Nome = "Lucas" },
            new Aluno { Id = 2, Nome = "Ana" },
            new Aluno { Id = 3, Nome = "nick" },
            new Aluno { Id = 4, Nome = "lu" }
        };

        [HttpGet("{id}")]

        public ActionResult<Aluno> GetId(int id)
        {
            var aluno = alunos.FirstOrDefault(x => x.Id == id);

            if (aluno == null)
            {
                return NotFound();
            }

            return Ok(aluno);
        }
                    [HttpPost]

        public ActionResult Post([FromBody] Aluno novoAluno)
        {
            alunos.Add(novoAluno);

            return Ok("Aluno cadastrado com sucesso");
    }
     [HttpPut("{id}")]

        public ActionResult Put(int id, [FromBody] Aluno alunoAtualizado)
        {
            var aluno = alunos.FirstOrDefault(a => a.Id == id);

            if (aluno == null)
            {
                return NotFound("Aluno não encontrado");
            }

            aluno.Nome = alunoAtualizado.Nome;

            return Ok("Aluno atualizado com sucesso");
        }

            [HttpDelete("{id}")]

        public ActionResult Delete(int id)
        {
            var aluno = alunos.FirstOrDefault(a => a.Id == id);

            if (aluno == null)
            {
                return NotFound("Aluno não encontrado");
            }

            alunos.Remove(aluno);

            return Ok("Aluno removido com sucesso");
    }
}
}