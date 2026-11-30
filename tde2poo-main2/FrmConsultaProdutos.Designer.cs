namespace tde_loja
{
    partial class FrmConsultaProdutos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlConsulta = new Panel();
            dgvProdutos = new DataGridView();
            colNome = new DataGridViewTextBoxColumn();
            colPreco = new DataGridViewTextBoxColumn();
            colEstoque = new DataGridViewTextBoxColumn();
            colDesconto = new DataGridViewTextBoxColumn();
            colTipo = new DataGridViewTextBoxColumn();
            lblConsulta = new Label();
            pnlConsulta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).BeginInit();
            SuspendLayout();
            // 
            // pnlConsulta
            // 
            pnlConsulta.BackColor = Color.White;
            pnlConsulta.BorderStyle = BorderStyle.FixedSingle;
            pnlConsulta.Controls.Add(dgvProdutos);
            pnlConsulta.Controls.Add(lblConsulta);
            pnlConsulta.Location = new Point(77, 12);
            pnlConsulta.Name = "pnlConsulta";
            pnlConsulta.Size = new Size(650, 450);
            pnlConsulta.TabIndex = 0;
            // 
            // dgvProdutos
            // 
            dgvProdutos.AllowUserToAddRows = false;
            dgvProdutos.AllowUserToDeleteRows = false;
            dgvProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProdutos.BackgroundColor = Color.White;
            dgvProdutos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProdutos.Columns.AddRange(new DataGridViewColumn[] { colNome, colPreco, colEstoque, colDesconto, colTipo });
            dgvProdutos.Location = new Point(25, 70);
            dgvProdutos.Name = "dgvProdutos";
            dgvProdutos.ReadOnly = true;
            dgvProdutos.RowHeadersVisible = false;
            dgvProdutos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProdutos.Size = new Size(598, 350);
            dgvProdutos.TabIndex = 1;
            // 
            // colNome
            // 
            colNome.HeaderText = "Nome";
            colNome.Name = "colNome";
            colNome.ReadOnly = true;
            // 
            // colPreco
            // 
            colPreco.HeaderText = "Preço";
            colPreco.Name = "colPreco";
            colPreco.ReadOnly = true;
            // 
            // colEstoque
            // 
            colEstoque.HeaderText = "Estoque";
            colEstoque.Name = "colEstoque";
            colEstoque.ReadOnly = true;
            // 
            // colDesconto
            // 
            colDesconto.HeaderText = "Desconto";
            colDesconto.Name = "colDesconto";
            colDesconto.ReadOnly = true;
            // 
            // colTipo
            // 
            colTipo.HeaderText = "Tipo de Produto";
            colTipo.Name = "colTipo";
            colTipo.ReadOnly = true;
            // 
            // lblConsulta
            // 
            lblConsulta.AutoSize = true;
            lblConsulta.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConsulta.ForeColor = Color.MidnightBlue;
            lblConsulta.Location = new Point(25, 25);
            lblConsulta.Name = "lblConsulta";
            lblConsulta.Size = new Size(210, 25);
            lblConsulta.TabIndex = 0;
            lblConsulta.Text = "Produtos Cadastrados";
            // 
            // FrmConsultaProdutos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(869, 522);
            Controls.Add(pnlConsulta);
            Name = "FrmConsultaProdutos";
            Text = "FrmConsultaProdutos";
            Load += FrmConsultaProdutos_Load;
            pnlConsulta.ResumeLayout(false);
            pnlConsulta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlConsulta;
        private Label lblConsulta;
        private DataGridView dgvProdutos;
        private DataGridViewTextBoxColumn colNome;
        private DataGridViewTextBoxColumn colPreco;
        private DataGridViewTextBoxColumn colEstoque;
        private DataGridViewTextBoxColumn colDesconto;
        private DataGridViewTextBoxColumn colTipo;
    }
}