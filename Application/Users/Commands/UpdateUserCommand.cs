namespace SenswiseCase1.Application.Users.Commands
{
    public class UpdateUserCommand
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Email { get; set; }
        public string? Adres { get; set; }
    }
}
