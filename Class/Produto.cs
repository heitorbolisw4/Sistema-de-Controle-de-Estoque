using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controle_Estoque.Class
{
    internal class Produto
    {

        private int codigo;
        private string descricao;
        private string fornecedor;
        private float preco;
        private int quantidade;

        public Produto(int codigo, string descricao, string fornecedor, float preco, int quantidade)
        {

            this.Codigo = codigo;
            this.Descricao = descricao;
            this.Preco = preco;
            this.Quantidade = quantidade;
            this.Fornecedor = fornecedor;

        }

        public int Codigo { get => codigo; set => codigo = value; }
        public string Descricao { get => descricao; set => descricao = value; }
        public string Fornecedor { get => fornecedor; set => fornecedor = value; }
        public float Preco { get => preco; set => preco = value; }
        public int Quantidade { get => quantidade; set => quantidade = value; }
    }
}
