using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace tde_loja
{
    public partial class FrmCadastroProduto : Form
    {
        public FrmCadastroProduto()
        {
            InitializeComponent();
            EsconderCampos();
        }

        private void EsconderCampos()
        {
            lblValidade.Visible = false;
            dtpValidade.Visible = false;
            lblTipoHigiene.Visible = false;
            txtTipoHigiene.Visible = false;
            lblVolume.Visible = false;
            txtVolumeMl.Visible = false;
        }

        private void cmbTipoProduto_SelectedIndexChanged(object sender, EventArgs e)
        {
            EsconderCampos();

            if (cmbTipoProduto.SelectedIndex == 0)
            {
                lblValidade.Visible = true;
                dtpValidade.Visible = true;
            }
            else if (cmbTipoProduto.SelectedIndex == 1)
            {
                lblTipoHigiene.Visible = true;
                txtTipoHigiene.Visible = true;
            }
            else if (cmbTipoProduto.SelectedIndex == 2)
            {
                lblVolume.Visible = true;
                txtVolumeMl.Visible = true;
            }
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {


            try
            {
                string nome = txtNomeProduto.Text;
                decimal preco = decimal.Parse(txtPreco.Text);
                int estoque = int.Parse(txtEstoque.Text);
                decimal desconto = decimal.Parse(txtDesconto.Text);

                if (nome == "")
                {
                    MessageBox.Show("Digite o nome do produto!");
                    return;
                }

                if (preco <= 0)
                {
                    MessageBox.Show("Digite um preço válido!");
                    return;
                }

                if (estoque < 0)
                {
                    MessageBox.Show("O estoque não pode ser negativo!");
                    return;
                }

                if (desconto < 0 || desconto > 100)
                {
                    MessageBox.Show("O desconto deve estar entre 0 e 100!");
                    return;
                }

                Produto produto;

                if (cmbTipoProduto.SelectedIndex == 0)
                {
                    produto = new ProdutoAlimenticio(
                        nome, preco, estoque, desconto, dtpValidade.Value);
                }
                else if (cmbTipoProduto.SelectedIndex == 1)
                {
                    if (txtTipoHigiene.Text == "")
                    {
                        MessageBox.Show("Digite o tipo de higiene!");
                        return;
                    }

                    produto = new ProdutoHigiene(
                        nome, preco, estoque, desconto, txtTipoHigiene.Text);
                }
                else if (cmbTipoProduto.SelectedIndex == 2)
                {
                    float volume = float.Parse(txtVolumeMl.Text);

                    if (volume <= 0)
                    {
                        MessageBox.Show("Digite um volume válido!");
                        return;
                    }

                    produto = new ProdutoLimpeza(
                        nome, preco, estoque, desconto, volume);
                }
                else
                {
                    MessageBox.Show("Selecione o tipo de produto!");
                    return;
                }

                GerenciadorProdutos.Produtos.Add(produto);

                MessageBox.Show("Produto cadastrado com sucesso!");

                btnLimpar_Click(sender, e);

            }
            catch (FormatException)
            {
                MessageBox.Show("Verifique os campos numéricos!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar: " + ex.Message);
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtNomeProduto.Clear();
            txtPreco.Clear();
            txtEstoque.Clear();
            txtDesconto.Clear();
            txtTipoHigiene.Clear();
            txtVolumeMl.Clear();

            cmbTipoProduto.SelectedIndex = -1;

            dtpValidade.Value = DateTime.Today;
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            FrmConsultaProdutos consulta = new FrmConsultaProdutos();
            consulta.ShowDialog();
        }
    }
}

