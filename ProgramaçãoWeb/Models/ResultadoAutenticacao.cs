namespace ProgramaçãoWeb.Models
{
    public class RespostaLogin // Ou o nome que você deu para a classe de resposta
    {
        public bool Sucesso { get; set; }
        public string Mensagem { get; set; }
        public string Redirect { get; set; }

        // ADICIONE ESTA LINHA ABAIXO:
        public string Token { get; set; }
    }
}