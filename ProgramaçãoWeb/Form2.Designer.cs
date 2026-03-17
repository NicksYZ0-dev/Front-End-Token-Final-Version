namespace ProgramaçãoWeb
{
    partial class Form2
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
            txtCodigo = new TextBox();
            txtProduto = new TextBox();
            txtPreco = new TextBox();
            txtEstoque = new TextBox();
            btnCadastrar = new Button();
            btnLimpar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnImagem = new Button();
            btnSair = new Button();
            label5 = new Label();
            btnVendas = new Button();
            panel1 = new Panel();
            label6 = new Label();
            panelImagem = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(35, 84);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(156, 23);
            txtCodigo.TabIndex = 0;
            // 
            // txtProduto
            // 
            txtProduto.Location = new Point(234, 84);
            txtProduto.Name = "txtProduto";
            txtProduto.Size = new Size(210, 23);
            txtProduto.TabIndex = 1;
            // 
            // txtPreco
            // 
            txtPreco.Location = new Point(35, 176);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(156, 23);
            txtPreco.TabIndex = 2;
            // 
            // txtEstoque
            // 
            txtEstoque.Location = new Point(35, 280);
            txtEstoque.Name = "txtEstoque";
            txtEstoque.Size = new Size(156, 23);
            txtEstoque.TabIndex = 3;
            txtEstoque.TextChanged += txtEstoque_TextChanged;
            // 
            // btnCadastrar
            // 
            btnCadastrar.BackColor = Color.Green;
            btnCadastrar.Cursor = Cursors.Hand;
            btnCadastrar.Location = new Point(4, 3);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(105, 42);
            btnCadastrar.TabIndex = 4;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.BackColor = Color.Orange;
            btnLimpar.Cursor = Cursors.Hand;
            btnLimpar.Location = new Point(4, 52);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(105, 42);
            btnLimpar.TabIndex = 5;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = false;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 66);
            label1.Name = "label1";
            label1.Size = new Size(46, 15);
            label1.TabIndex = 6;
            label1.Text = "Código";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(35, 158);
            label2.Name = "label2";
            label2.Size = new Size(37, 15);
            label2.TabIndex = 7;
            label2.Text = "Preço";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(234, 66);
            label3.Name = "label3";
            label3.Size = new Size(103, 15);
            label3.TabIndex = 8;
            label3.Text = "Nome do Produto";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(32, 259);
            label4.Name = "label4";
            label4.Size = new Size(49, 15);
            label4.TabIndex = 9;
            label4.Text = "Estoque";
            // 
            // btnImagem
            // 
            btnImagem.BackColor = Color.Yellow;
            btnImagem.Cursor = Cursors.Hand;
            btnImagem.Location = new Point(234, 280);
            btnImagem.Name = "btnImagem";
            btnImagem.Size = new Size(134, 26);
            btnImagem.TabIndex = 10;
            btnImagem.Text = "Imagem";
            btnImagem.UseVisualStyleBackColor = false;
            btnImagem.Click += btnImagem_Click;
            // 
            // btnSair
            // 
            btnSair.BackColor = Color.Red;
            btnSair.Cursor = Cursors.Hand;
            btnSair.Location = new Point(3, 100);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(105, 42);
            btnSair.TabIndex = 11;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += btnSair_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(234, 140);
            label5.Name = "label5";
            label5.Size = new Size(51, 15);
            label5.TabIndex = 13;
            label5.Text = "Imagem";
            // 
            // btnVendas
            // 
            btnVendas.BackColor = Color.RoyalBlue;
            btnVendas.Cursor = Cursors.Hand;
            btnVendas.Location = new Point(458, 12);
            btnVendas.Name = "btnVendas";
            btnVendas.Size = new Size(105, 42);
            btnVendas.TabIndex = 14;
            btnVendas.Text = "Tela de Vendas";
            btnVendas.UseVisualStyleBackColor = false;
            btnVendas.Click += btnVendas_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnLimpar);
            panel1.Controls.Add(btnSair);
            panel1.Controls.Add(btnCadastrar);
            panel1.Location = new Point(451, 140);
            panel1.Name = "panel1";
            panel1.Size = new Size(112, 149);
            panel1.TabIndex = 15;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 20F);
            label6.Location = new Point(32, 9);
            label6.Name = "label6";
            label6.Size = new Size(274, 37);
            label6.TabIndex = 16;
            label6.Text = "Cadastro de Produtos";
            // 
            // panelImagem
            // 
            panelImagem.BackColor = Color.White;
            panelImagem.BorderStyle = BorderStyle.FixedSingle;
            panelImagem.Location = new Point(234, 164);
            panelImagem.Name = "panelImagem";
            panelImagem.Size = new Size(134, 110);
            panelImagem.TabIndex = 17;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(575, 342);
            Controls.Add(panelImagem);
            Controls.Add(label6);
            Controls.Add(btnVendas);
            Controls.Add(label5);
            Controls.Add(btnImagem);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtEstoque);
            Controls.Add(txtPreco);
            Controls.Add(txtProduto);
            Controls.Add(txtCodigo);
            Controls.Add(panel1);
            Cursor = Cursors.IBeam;
            Name = "Form2";
            Text = "Cadastro";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCodigo;
        private TextBox txtProduto;
        private TextBox txtPreco;
        private TextBox txtEstoque;
        private Button btnCadastrar;
        private Button btnLimpar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnImagem;
        private Button btnSair;
        private Label label5;
        private Button btnVendas;
        private Panel panel1;
        private Label label6;
        private Panel panelImagem;
    }
}