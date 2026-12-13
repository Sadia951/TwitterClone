
namespace TwitterClone.Domain.Entities;

public class User : BaseEntity
{
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public string Email { get; set; }

    public User()
    {
        Firstname = string.Empty;
        Lastname = string.Empty;
        Email = string.Empty;
    }

    public User(string firstname, string lastname, string email)
    {
        Firstname = firstname;
        Lastname = lastname;
        Email = email;
    }
}
