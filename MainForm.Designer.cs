namespace Controle_Estoque
{
    partial class MainForm
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.Container_Estoque = new System.Windows.Forms.Panel();
            this.btnRemoverSelecionado = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.BtnNovoProduto = new System.Windows.Forms.Button();
            this.LvwEstoque = new System.Windows.Forms.ListView();
            this.tbBuscaPorNome = new System.Windows.Forms.TextBox();
            this.LbBuscaPorNome = new System.Windows.Forms.Label();
            this.LbEstoque = new System.Windows.Forms.Label();
            this.Container_Cadastro = new System.Windows.Forms.Panel();
            this.tbxFornecedor = new System.Windows.Forms.TextBox();
            this.tbxPreco = new System.Windows.Forms.TextBox();
            this.BtnSalvar = new System.Windows.Forms.Button();
            this.tbxDesc = new System.Windows.Forms.TextBox();
            this.tbxQtd = new System.Windows.Forms.TextBox();
            this.tbxCodigo = new System.Windows.Forms.TextBox();
            this.lbQuantidade = new System.Windows.Forms.Label();
            this.lbPreco = new System.Windows.Forms.Label();
            this.lbFornecedor = new System.Windows.Forms.Label();
            this.lbDescricao = new System.Windows.Forms.Label();
            this.lbCodigo = new System.Windows.Forms.Label();
            this.LbCadastro = new System.Windows.Forms.Label();
            this.Container_Estoque.SuspendLayout();
            this.Container_Cadastro.SuspendLayout();
            this.SuspendLayout();
            // 
            // Container_Estoque
            // 
            this.Container_Estoque.Controls.Add(this.btnRemoverSelecionado);
            this.Container_Estoque.Controls.Add(this.btnEditar);
            this.Container_Estoque.Controls.Add(this.BtnNovoProduto);
            this.Container_Estoque.Controls.Add(this.LvwEstoque);
            this.Container_Estoque.Controls.Add(this.tbBuscaPorNome);
            this.Container_Estoque.Controls.Add(this.LbBuscaPorNome);
            this.Container_Estoque.Controls.Add(this.LbEstoque);
            this.Container_Estoque.Location = new System.Drawing.Point(12, 5);
            this.Container_Estoque.Name = "Container_Estoque";
            this.Container_Estoque.Size = new System.Drawing.Size(672, 580);
            this.Container_Estoque.TabIndex = 0;
            // 
            // btnRemoverSelecionado
            // 
            this.btnRemoverSelecionado.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoverSelecionado.Location = new System.Drawing.Point(411, 520);
            this.btnRemoverSelecionado.Name = "btnRemoverSelecionado";
            this.btnRemoverSelecionado.Padding = new System.Windows.Forms.Padding(5);
            this.btnRemoverSelecionado.Size = new System.Drawing.Size(236, 42);
            this.btnRemoverSelecionado.TabIndex = 3;
            this.btnRemoverSelecionado.Text = "Remover Selecionado";
            this.btnRemoverSelecionado.UseVisualStyleBackColor = true;
            // 
            // btnEditar
            // 
            this.btnEditar.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditar.Location = new System.Drawing.Point(159, 520);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Padding = new System.Windows.Forms.Padding(5);
            this.btnEditar.Size = new System.Drawing.Size(234, 42);
            this.btnEditar.TabIndex = 3;
            this.btnEditar.Text = "Editar Selecionado";
            this.btnEditar.UseVisualStyleBackColor = true;
            // 
            // BtnNovoProduto
            // 
            this.BtnNovoProduto.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnNovoProduto.Location = new System.Drawing.Point(37, 520);
            this.BtnNovoProduto.Name = "BtnNovoProduto";
            this.BtnNovoProduto.Padding = new System.Windows.Forms.Padding(5);
            this.BtnNovoProduto.Size = new System.Drawing.Size(116, 42);
            this.BtnNovoProduto.TabIndex = 3;
            this.BtnNovoProduto.Text = "Novo";
            this.BtnNovoProduto.UseVisualStyleBackColor = true;
            // 
            // LvwEstoque
            // 
            this.LvwEstoque.HideSelection = false;
            this.LvwEstoque.Location = new System.Drawing.Point(37, 146);
            this.LvwEstoque.Name = "LvwEstoque";
            this.LvwEstoque.Size = new System.Drawing.Size(610, 368);
            this.LvwEstoque.TabIndex = 2;
            this.LvwEstoque.UseCompatibleStateImageBehavior = false;
            // 
            // tbBuscaPorNome
            // 
            this.tbBuscaPorNome.Location = new System.Drawing.Point(224, 100);
            this.tbBuscaPorNome.Name = "tbBuscaPorNome";
            this.tbBuscaPorNome.Size = new System.Drawing.Size(423, 22);
            this.tbBuscaPorNome.TabIndex = 1;
            // 
            // LbBuscaPorNome
            // 
            this.LbBuscaPorNome.AutoSize = true;
            this.LbBuscaPorNome.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbBuscaPorNome.Location = new System.Drawing.Point(33, 99);
            this.LbBuscaPorNome.Name = "LbBuscaPorNome";
            this.LbBuscaPorNome.Size = new System.Drawing.Size(174, 20);
            this.LbBuscaPorNome.TabIndex = 0;
            this.LbBuscaPorNome.Text = "Busca por nome:";
            // 
            // LbEstoque
            // 
            this.LbEstoque.AutoSize = true;
            this.LbEstoque.Font = new System.Drawing.Font("MS Gothic", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbEstoque.Location = new System.Drawing.Point(31, 30);
            this.LbEstoque.Name = "LbEstoque";
            this.LbEstoque.Size = new System.Drawing.Size(134, 33);
            this.LbEstoque.TabIndex = 0;
            this.LbEstoque.Text = "Estoque";
            // 
            // Container_Cadastro
            // 
            this.Container_Cadastro.Controls.Add(this.tbxFornecedor);
            this.Container_Cadastro.Controls.Add(this.tbxPreco);
            this.Container_Cadastro.Controls.Add(this.BtnSalvar);
            this.Container_Cadastro.Controls.Add(this.tbxDesc);
            this.Container_Cadastro.Controls.Add(this.tbxQtd);
            this.Container_Cadastro.Controls.Add(this.tbxCodigo);
            this.Container_Cadastro.Controls.Add(this.lbQuantidade);
            this.Container_Cadastro.Controls.Add(this.lbPreco);
            this.Container_Cadastro.Controls.Add(this.lbFornecedor);
            this.Container_Cadastro.Controls.Add(this.lbDescricao);
            this.Container_Cadastro.Controls.Add(this.lbCodigo);
            this.Container_Cadastro.Controls.Add(this.LbCadastro);
            this.Container_Cadastro.Location = new System.Drawing.Point(690, 5);
            this.Container_Cadastro.Name = "Container_Cadastro";
            this.Container_Cadastro.Size = new System.Drawing.Size(401, 580);
            this.Container_Cadastro.TabIndex = 0;
            // 
            // tbxFornecedor
            // 
            this.tbxFornecedor.Location = new System.Drawing.Point(148, 203);
            this.tbxFornecedor.Name = "tbxFornecedor";
            this.tbxFornecedor.Size = new System.Drawing.Size(221, 22);
            this.tbxFornecedor.TabIndex = 3;
            // 
            // tbxPreco
            // 
            this.tbxPreco.Location = new System.Drawing.Point(148, 260);
            this.tbxPreco.Name = "tbxPreco";
            this.tbxPreco.Size = new System.Drawing.Size(98, 22);
            this.tbxPreco.TabIndex = 3;
            // 
            // BtnSalvar
            // 
            this.BtnSalvar.Font = new System.Drawing.Font("MS Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSalvar.Location = new System.Drawing.Point(99, 520);
            this.BtnSalvar.Name = "BtnSalvar";
            this.BtnSalvar.Padding = new System.Windows.Forms.Padding(5);
            this.BtnSalvar.Size = new System.Drawing.Size(213, 42);
            this.BtnSalvar.TabIndex = 3;
            this.BtnSalvar.Text = "Salvar";
            this.BtnSalvar.UseVisualStyleBackColor = true;
            this.BtnSalvar.Click += new System.EventHandler(this.BtnSalvar_Click);
            // 
            // tbxDesc
            // 
            this.tbxDesc.Location = new System.Drawing.Point(148, 146);
            this.tbxDesc.Name = "tbxDesc";
            this.tbxDesc.Size = new System.Drawing.Size(221, 22);
            this.tbxDesc.TabIndex = 2;
            // 
            // tbxQtd
            // 
            this.tbxQtd.Location = new System.Drawing.Point(148, 360);
            this.tbxQtd.Name = "tbxQtd";
            this.tbxQtd.Size = new System.Drawing.Size(98, 22);
            this.tbxQtd.TabIndex = 1;
            // 
            // tbxCodigo
            // 
            this.tbxCodigo.Location = new System.Drawing.Point(148, 309);
            this.tbxCodigo.Name = "tbxCodigo";
            this.tbxCodigo.Size = new System.Drawing.Size(98, 22);
            this.tbxCodigo.TabIndex = 1;
            // 
            // lbQuantidade
            // 
            this.lbQuantidade.AutoSize = true;
            this.lbQuantidade.Font = new System.Drawing.Font("MS Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbQuantidade.Location = new System.Drawing.Point(73, 365);
            this.lbQuantidade.Name = "lbQuantidade";
            this.lbQuantidade.Size = new System.Drawing.Size(48, 17);
            this.lbQuantidade.TabIndex = 0;
            this.lbQuantidade.Text = "Qtd:";
            // 
            // lbPreco
            // 
            this.lbPreco.AutoSize = true;
            this.lbPreco.Font = new System.Drawing.Font("MS Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPreco.Location = new System.Drawing.Point(63, 261);
            this.lbPreco.Name = "lbPreco";
            this.lbPreco.Size = new System.Drawing.Size(68, 17);
            this.lbPreco.TabIndex = 0;
            this.lbPreco.Text = "Preço:";
            // 
            // lbFornecedor
            // 
            this.lbFornecedor.AutoSize = true;
            this.lbFornecedor.Font = new System.Drawing.Font("MS Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFornecedor.Location = new System.Drawing.Point(25, 208);
            this.lbFornecedor.Name = "lbFornecedor";
            this.lbFornecedor.Size = new System.Drawing.Size(118, 17);
            this.lbFornecedor.TabIndex = 0;
            this.lbFornecedor.Text = "Fornecedor:";
            // 
            // lbDescricao
            // 
            this.lbDescricao.AutoSize = true;
            this.lbDescricao.Font = new System.Drawing.Font("MS Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDescricao.Location = new System.Drawing.Point(35, 146);
            this.lbDescricao.Name = "lbDescricao";
            this.lbDescricao.Size = new System.Drawing.Size(108, 17);
            this.lbDescricao.TabIndex = 0;
            this.lbDescricao.Text = "Descrição:";
            // 
            // lbCodigo
            // 
            this.lbCodigo.AutoSize = true;
            this.lbCodigo.Font = new System.Drawing.Font("MS Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCodigo.Location = new System.Drawing.Point(53, 309);
            this.lbCodigo.Name = "lbCodigo";
            this.lbCodigo.Size = new System.Drawing.Size(78, 17);
            this.lbCodigo.TabIndex = 0;
            this.lbCodigo.Text = "Código:";
            // 
            // LbCadastro
            // 
            this.LbCadastro.AutoSize = true;
            this.LbCadastro.Font = new System.Drawing.Font("MS Gothic", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbCadastro.Location = new System.Drawing.Point(50, 30);
            this.LbCadastro.Name = "LbCadastro";
            this.LbCadastro.Size = new System.Drawing.Size(151, 33);
            this.LbCadastro.TabIndex = 0;
            this.LbCadastro.Text = "Cadastro";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1103, 597);
            this.Controls.Add(this.Container_Cadastro);
            this.Controls.Add(this.Container_Estoque);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.Container_Estoque.ResumeLayout(false);
            this.Container_Estoque.PerformLayout();
            this.Container_Cadastro.ResumeLayout(false);
            this.Container_Cadastro.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel Container_Estoque;
        private System.Windows.Forms.Label LbEstoque;
        private System.Windows.Forms.Panel Container_Cadastro;
        private System.Windows.Forms.Label LbCadastro;
        private System.Windows.Forms.Label LbBuscaPorNome;
        private System.Windows.Forms.Label lbCodigo;
        private System.Windows.Forms.Button BtnNovoProduto;
        private System.Windows.Forms.ListView LvwEstoque;
        private System.Windows.Forms.TextBox tbBuscaPorNome;
        private System.Windows.Forms.Button btnRemoverSelecionado;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Label lbQuantidade;
        private System.Windows.Forms.Label lbPreco;
        private System.Windows.Forms.Label lbFornecedor;
        private System.Windows.Forms.Label lbDescricao;
        private System.Windows.Forms.TextBox tbxCodigo;
        private System.Windows.Forms.TextBox tbxPreco;
        private System.Windows.Forms.TextBox tbxDesc;
        private System.Windows.Forms.TextBox tbxQtd;
        private System.Windows.Forms.TextBox tbxFornecedor;
        private System.Windows.Forms.Button BtnSalvar;
    }
}

