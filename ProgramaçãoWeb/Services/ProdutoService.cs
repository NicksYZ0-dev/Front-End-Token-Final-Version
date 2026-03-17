using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ProgramaçãoWeb.Models;

namespace ProgramaçãoWeb.Services
{
    public class ProdutoService
    {
        private static readonly HttpClient client = new HttpClient();

        public async Task<bool> CadastrarProduto(Produto produto)
        {
            // O IP aqui deve ser o mesmo do Aluno 2
            string url = "http://172.16.78.56:3000/produtos";

            var json = JsonConvert.SerializeObject(produto);
            var conteudo = new StringContent(json, Encoding.UTF8, "application/json");

            var resposta = await client.PostAsync(url, conteudo);
            return resposta.IsSuccessStatusCode;
        }
    }
}