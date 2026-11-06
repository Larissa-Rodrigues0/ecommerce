using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecommerce.Models
{
    internal class Cliente
    {
        public int ID { get; set; }
        public string Nome { get; set; }
        public Cliente()
        {
            this.Nome = string.Empty;
        }
    }
}
