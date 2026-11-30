using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace tde_loja
{
    public partial class FrmConsultaProdutos : Form
    {
        public FrmConsultaProdutos()
        {
            InitializeComponent();
        }

        private void FrmConsultaProdutos_Load(object sender, EventArgs e)
        {
            dgvProdutos.Rows.Clear();

            foreach (Produto produto in GerenciadorProdutos.Produtos)
            {
                dgvProdutos.Rows.Add(
                    produto.Nome,
                    produto.Preco.ToString("C"),
                    produto.Estoque,
                    produto.Desconto + "%",
                    produto.TipoProduto());
            }
        }
    }
}
