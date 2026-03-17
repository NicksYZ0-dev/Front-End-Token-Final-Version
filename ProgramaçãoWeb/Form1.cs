using ProgramaçãoWeb.Models;
using ProgramaçãoWeb.Services;
using System;
using System.Windows.Forms;

namespace ProgramaçãoWeb
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private async void btnEntrar_Click(object sender, EventArgs e)
        {
            btnEntrar.Enabled = false;
            try
            {
                Usuario user = new Usuario { Login = txtUsuario.Text, Senha = txtSenha.Text };
                AutenticacaoService auth = new AutenticacaoService();
                var resultado = await auth.ValidarLoginComDetalhes(user);

                if (resultado != null && resultado.Sucesso)
                {
                    string token = resultado.Token;
                    string destino = resultado.Redirect?.ToLower();

                    MessageBox.Show($"Bem-vindo! \n\nToken Real Gerado: \n{token}", "Login Realizado");

                    if (destino == "cadastrar_produtos")
                    {
                        Form2 tela = new Form2(token);
                        this.Hide();
                        tela.ShowDialog();
                        this.Close();
                    }
                    else if (destino == "vendas")
                    {
                        Form3 telaVendas = new Form3(token);
                        this.Hide();
                        telaVendas.ShowDialog();
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show(resultado?.Mensagem ?? "Login inválido.");
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
            btnEntrar.Enabled = true;
        }

        private void btnSair_Click(object sender, EventArgs e) => Application.Exit();

        private void btnGit_Click(object sender, EventArgs e)
        {
            try
            {
                string url = "https://github.com/NicksYZ0-dev";
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível abrir o navegador: " + ex.Message);
            }
        }
    }
}