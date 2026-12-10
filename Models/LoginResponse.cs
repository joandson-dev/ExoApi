
namespace Chapter.webApi.Models
{
    public class LoginResponse
    {
        public string Token { get; set; }

        public string Tipo { get; set; }

        public DateTime Expiracao { get; set; }
    }
}
