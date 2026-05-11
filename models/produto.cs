using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace segunda11._05.models
{
    public class Produto
    {
         public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public decimal Preco { get; set; }
        
        public int Estoque { get; set; }
    }
}