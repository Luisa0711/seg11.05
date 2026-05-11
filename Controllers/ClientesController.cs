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

public class ClienteController : ControllerBase
{
    private static List<Cliente> clientes = new List<Cliente>()
    {
        new Cliente { Id = 1, Nome = "Maria" },
        new Cliente { Id = 2, Nome = "João" }
    };

    [HttpGet]

    public ActionResult<IEnumerable<Cliente>> Get()
    {
        return Ok(clientes);
    }
         [HttpPost]

        public ActionResult Post([FromBody] Cliente novoCliente)
        {
            clientes.Add(novoCliente);

            return Ok("Cliente cadastrado com sucesso");
        }
                  [HttpPut("{id}")]

        public ActionResult Put(int id, [FromBody] Cliente clienteAtualizado)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);

            if (cliente == null)
            {
                return NotFound("Cliente não encontrado");
            }

            cliente.Nome = clienteAtualizado.Nome;

            return Ok("Cliente atualizado com sucesso");
        }
               [HttpDelete("{id}")]

        public ActionResult Delete(int id)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);

            if (cliente == null)
            {
                return NotFound("Cliente não encontrado");
            }

            clientes.Remove(cliente);

            return Ok("Cliente excluído com sucesso");
        }
}
}