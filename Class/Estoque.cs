using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controle_Estoque.Class
{
    internal class Estoque
    {
        private List<Produto> produtos;
        internal List<Produto> Produtos { get => produtos; set => produtos = value; }

        public Estoque()
        {
            this.produtos = new List<Produto>();
        }
        public bool AddProduto(Produto _produto)
        {
            bool validaCodigo = produtos.Any(p => p.Codigo == _produto.Codigo);

            if (!validaCodigo)
            {
                return true;
            }
            produtos.Add(_produto);
            return false;
        }


         
    }
}
