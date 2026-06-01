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
    public class CarroController : ControllerBase
    {
        private static List<Carro> carros = new List<Carro>()
        {
            new Carro { Id = 1, Marca = "Ford", Modelo = "2019" },
            new Carro { Id = 2, Marca = "Chevrolet", Modelo = "2020" },
            new Carro { Id = 3, Marca = "celta", Modelo = "2016" },
            new Carro { Id = 4, Marca = "byd", Modelo = "2027" }
        };

     
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(carros);
        }

       
        [HttpGet("{id}")]
        public IActionResult GetId(int id)
        {
            var carro = carros.FirstOrDefault(x => x.Id == id);

            if (carro == null)
            {
                return NotFound();
            }

            return Ok(carro);
        }

     
        [HttpPost]
        public IActionResult Post(Carro carro)
        {
            carros.Add(carro);

            return Ok();
        }

    
        [HttpPut("{id}")]
        public IActionResult Put(int id, Carro novoCarro)
        {
            var carro = carros.FirstOrDefault(x => x.Id == id);

            if (carro == null)
            {
                return NotFound();
            }

            carro.Marca = novoCarro.Marca;
            carro.Modelo = novoCarro.Modelo;

            return NoContent();
        }

     
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var carro = carros.FirstOrDefault(x => x.Id == id);

            if (carro == null)
            {
                return NotFound();
            }

            carros.Remove(carro);

            return NoContent();
        }
    }
}