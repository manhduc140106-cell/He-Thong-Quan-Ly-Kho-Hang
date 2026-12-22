namespace KhoHang_V1.Models
{
    public sealed class UserSession
    {
        public string Username { get; }
        public string FullName { get; }
        public UserRole Role { get; }

        public UserSession(string username, string fullName, UserRole role)
        {
            Username = username;
            FullName = fullName;
            Role = role;
        }
    }
}
