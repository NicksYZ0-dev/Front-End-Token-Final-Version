using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ProgramaçãoWeb.Models;

namespace ProgramaçãoWeb.Services
{
    // Esta classe resolve o erro do "resultado.Sucesso" e agora o do "Perfil"
    public class RespostaLogin
    {
        public bool Sucesso { get; set; }
        public string Mensagem { get; set; }
        public string Redirect { get; set; }

        // ESTA É A LINHA QUE ESTÁ FALTANDO:
        public string Token { get; set; }
    }

    public class AutenticacaoService
    {
        private static readonly HttpClient client = new HttpClient();

        public async Task<RespostaLogin> ValidarLoginComDetalhes(Usuario usuario)
        {
            // IP DO SEU COLEGA (Aluno 2)
            string url = "http://172.16.78.56:3000/login";

            try
            {
                var json = JsonConvert.SerializeObject(usuario);
                var conteudo = new StringContent(json, Encoding.UTF8, "application/json");

                var resposta = await client.PostAsync(url, conteudo);
                string corpoResposta = await resposta.Content.ReadAsStringAsync();

                if (resposta.IsSuccessStatusCode)
                {
                    // Tenta ler o perfil que vem do Node.js
                    // Se o Aluno 2 mandar o JSON com "perfil", o JsonConvert vai preencher sozinho
                    var resultado = JsonConvert.DeserializeObject<RespostaLogin>(corpoResposta);

                    // Garante que o Sucesso seja true se o status for OK
                    if (resultado != null) resultado.Sucesso = true;

                    return resultado;
                }
                else
                {
                    return new RespostaLogin
                    {
                        Sucesso = false,
                        Mensagem = $"Status: {resposta.StatusCode} - Servidor diz: {corpoResposta}"
                    };
                }
            }
            catch (Exception ex)
            {
                return new RespostaLogin { Sucesso = false, Mensagem = "Erro de conexão: " + ex.Message };
            }
        }
    }
}