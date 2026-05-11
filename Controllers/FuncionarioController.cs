using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace segunda11._05.models
{ 
    [ApiController]
    [Route("api/[controller]")]

    public class FuncionarioController : ControllerBase
    {
        private static List<Funcionario> funcionarios = new List<Funcionario>()
        {
            new Funcionario { Id = 1, Nome = "lu" },
            new Funcionario { Id = 2, Nome = "nick" }
        };

        [HttpGet]

        public ActionResult<IEnumerable<Funcionario>> Get()
        {
            return Ok(funcionarios);
        }

        [HttpPost]

        public ActionResult Post([FromBody] Funcionario novoFuncionario)
        {
            funcionarios.Add(novoFuncionario);

            return Ok("Funcionário cadastrado com sucesso");
        }
    }
}