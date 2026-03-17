namespace ProgramaçãoWeb
{
    partial class Form3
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
            dgvProdutos = new DataGridView();
            txtQtdVenda = new TextBox();
            lblTotal = new Label();
            btnAdicionarCarrinho = new Button();
            btnFinalizar = new Button();
            panel1 = new Panel();
            dgvCarrinho = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCarrinho).BeginInit();
            SuspendLayout();
            // 
            // dgvProdutos
            // 
            dgvProdutos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProdutos.Location = new Point(-1, 0);
            dgvProdutos.Name = "dgvProdutos";
            dgvProdutos.Size = new Size(446, 24);
            dgvProdutos.TabIndex = 0;
            // 
            // txtQtdVenda
            // 
            txtQtdVenda.Location = new Point(155, 416);
            txtQtdVenda.Name = "txtQtdVenda";
            txtQtdVenda.Size = new Size(125, 23);
            txtQtdVenda.TabIndex = 1;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(155, 398);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(125, 15);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "Quantidade de Vendas";
            // 
            // btnAdicionarCarrinho
            // 
            btnAdicionarCarrinho.BackColor = Color.PeachPuff;
            btnAdicionarCarrinho.Location = new Point(3, 3);
            btnAdicionarCarrinho.Name = "btnAdicionarCarrinho";
            btnAdicionarCarrinho.Size = new Size(112, 48);
            btnAdicionarCarrinho.TabIndex = 3;
            btnAdicionarCarrinho.Text = "Adicionar ao Carrinho";
            btnAdicionarCarrinho.UseVisualStyleBackColor = false;
            // 
            // btnFinalizar
            // 
            btnFinalizar.BackColor = Color.GreenYellow;
            btnFinalizar.Location = new Point(3, 57);
            btnFinalizar.Name = "btnFinalizar";
            btnFinalizar.Size = new Size(112, 48);
            btnFinalizar.TabIndex = 4;
            btnFinalizar.Text = "Finalizar Venda";
            btnFinalizar.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnAdicionarCarrinho);
            panel1.Controls.Add(btnFinalizar);
            panel1.Location = new Point(312, 334);
            panel1.Name = "panel1";
            panel1.Size = new Size(119, 107);
            panel1.TabIndex = 5;
            // 
            // dgvCarrinho
            // 
            dgvCarrinho.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCarrinho.Location = new Point(15, 39);
            dgvCarrinho.Name = "dgvCarrinho";
            dgvCarrinho.Size = new Size(416, 289);
            dgvCarrinho.TabIndex = 6;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(443, 453);
            Controls.Add(dgvCarrinho);
            Controls.Add(panel1);
            Controls.Add(lblTotal);
            Controls.Add(txtQtdVenda);
            Controls.Add(dgvProdutos);
            Name = "Form3";
            Text = "Vendas";
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCarrinho).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvProdutos;
        private TextBox txtQtdVenda;
        private Label lblTotal;
        private Button btnAdicionarCarrinho;
        private Button btnFinalizar;
        private Panel panel1;
        private DataGridView dgvCarrinho;
    }
}