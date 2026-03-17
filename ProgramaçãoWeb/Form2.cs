using Newtonsoft.Json;
using System;
using System.Drawing;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Windows.Forms;

namespace ProgramaçãoWeb
{
    public partial class Form2 : Form
    {
        private readonly string _token;

        public Form2(string token)
        {
            InitializeComponent();
            _token = token;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnImagem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Imagens|*.jpg;*.png;*.jpeg";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    panelImagem.BackgroundImage = Image.FromFile(ofd.FileName);
                    panelImagem.BackgroundImageLayout = ImageLayout.Zoom;
                }
            }
        }

        private async void btnCadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                var novoProduto = new Produto
                {
                    Nome = txtProduto.Text,
                    Preco = decimal.Parse(txtPreco.Text),
                    Quantidade = int.Parse(txtEstoque.Text)
                };

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);

                    var json = JsonConvert.SerializeObject(novoProduto);
                    var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                    var response = await client.PostAsync("http://172.16.78.56:3000/produtos", content);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show($"{novoProduto.Nome} cadastrado com sucesso!");
                        btnLimpar.PerformClick(); // Reutiliza a função de limpar

                        foreach (Form f in Application.OpenForms)
                        {
                            if (f is Form3 telaVendas)
                            {
                                await telaVendas.AtualizarTabela();
                            }
                        }
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        MessageBox.Show("Sua sessão expirou. Faça login novamente.");
                    }
                    else
                    {
                        MessageBox.Show("Erro ao cadastrar: " + response.ReasonPhrase);
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Preencha os campos corretamente!");
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtCodigo.Clear();
            txtProduto.Clear();
            txtPreco.Clear();
            txtEstoque.Clear();
            panelImagem.BackgroundImage = null;
            txtProduto.Focus();
        }

        private void btnVendas_Click(object sender, EventArgs e)
        {
            new Form3(_token).Show();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Sair?", "Confirmação", MessageBoxButtons.YesNo) == DialogResult.Yes)
                this.Close();
        }

        private void txtEstoque_TextChanged(object sender, EventArgs e) { }
    }
}