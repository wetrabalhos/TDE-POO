using System;
using System.Drawing;
using System.Windows.Forms;

namespace tde_loja
{
    public class FrmEstoque : Form
    {
        private DataGridView dgvEstoque;
        private NumericUpDown nudEntrada;
        private Button btnAdicionar;

        public FrmEstoque()
        {
            Text = "Controle de Estoque";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(850, 560);
            MinimumSize = new Size(700, 450);
            BackColor = Color.White;

            CriarControles();
            AtualizarTabela();
        }

        private void CriarControles()
        {
            Label titulo = new Label
            {
                Text = "Controle de Estoque",
                Font = new Font("Segoe UI", 19, FontStyle.Bold),
                ForeColor = Color.MidnightBlue,
                Location = new Point(25, 20),
                AutoSize = true
            };

            dgvEstoque = new DataGridView
            {
                Location = new Point(25, 75),
                Size = new Size(780, 320),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White
            };

            dgvEstoque.Columns.Add("Nome", "Produto");
            dgvEstoque.Columns.Add("Tipo", "Tipo");
            dgvEstoque.Columns.Add("Estoque", "Quantidade em estoque");

            Label lblEntrada = new Label
            {
                Text = "Quantidade para adicionar:",
                Location = new Point(25, 420),
                AutoSize = true
            };

            nudEntrada = new NumericUpDown
            {
                Location = new Point(220, 416),
                Width = 100,
                Minimum = 1,
                Maximum = 100000,
                Value = 1
            };

            btnAdicionar = new Button
            {
                Text = "Adicionar ao Estoque",
                Location = new Point(345, 412),
                Size = new Size(190, 36),
                BackColor = Color.MidnightBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            btnAdicionar.Click += BtnAdicionar_Click;

            Controls.AddRange(new Control[] { titulo, dgvEstoque, lblEntrada, nudEntrada, btnAdicionar });
        }

        private void AtualizarTabela()
        {
            dgvEstoque.Rows.Clear();

            foreach (Produto produto in GerenciadorProdutos.Produtos)
            {
                int indice = dgvEstoque.Rows.Add(
                    produto.Nome,
                    produto.TipoProduto(),
                    produto.Estoque);

                dgvEstoque.Rows[indice].Tag = produto;
            }
        }

        private void BtnAdicionar_Click(object sender, EventArgs e)
        {
            if (dgvEstoque.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um produto na tabela.");
                return;
            }

            Produto produto = dgvEstoque.SelectedRows[0].Tag as Produto;
            if (produto == null)
            {
                MessageBox.Show("Não foi possível identificar o produto selecionado.");
                return;
            }

            try
            {
                produto.Estoque += decimal.ToInt32(nudEntrada.Value);
                AtualizarTabela();
                MessageBox.Show("Estoque atualizado com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar o estoque: " + ex.Message);
            }
        }
    }
}
