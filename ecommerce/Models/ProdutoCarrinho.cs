using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecommerce.Models
{
    internal class ProdutoCarrinho
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public double Preco { get; set; }
        public double Quantidade { get; set; }

        public ProdutoCarrinho()
        {

        }

       
    }
}
