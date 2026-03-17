using Newtonsoft.Json;

namespace ProgramaçãoWeb.Models
{
    public class Usuario
    {
        public string Login { get; set; }
        public string Senha { get; set; }
        public string Token { get; set; }
    }
}