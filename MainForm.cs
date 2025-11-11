using Controle_Estoque.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Controle_Estoque
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            
        }

        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            // fazer a validacao de modo defensivo

            try
            {
                if(string.IsNullOrWhiteSpace(tbxCodigo.Text) ||
                    string.IsNullOrWhiteSpace(tbxFornecedor.Text) ||
                    string.IsNullOrWhiteSpace(tbxPreco.Text) ||
                    string.IsNullOrWhiteSpace(tbxQtd.Text) ||
                    string.IsNullOrWhiteSpace(tbxDesc.Text))
                {
                    throw new FormatException("Insira todos os cados para cadastrar");
                }
                

                Produto produto = new Produto(int.Parse(tbxCodigo.Text), tbxDesc.Text, tbxFornecedor.Text, float.Parse(tbxPreco.Text), int.Parse(tbxQtd.Text));
                MessageBox.Show($"{produto.Descricao} do código {produto.Codigo} foi adicionado com sucesso");


                Limpar();
            }
            catch(FormatException ex)
            {
                MessageBox.Show(ex.Message );
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void Limpar()
        {
            tbxCodigo.Text = string.Empty;
            tbxDesc.Text = string.Empty;
            tbxFornecedor.Text = string.Empty;
            tbxPreco.Text = string.Empty;
            tbxQtd.Text = string.Empty;
        }
        //private void ConfigListView()
        //{
        //    LvwEstoque.Columns.Clear();

        //    LvwEstoque.Columns.Add()
        //}
    }
}
