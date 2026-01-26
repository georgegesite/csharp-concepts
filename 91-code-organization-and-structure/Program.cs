using MyApp.Models;

User user = new User { Name = "Alice" };
Console.WriteLine(user.Name);

namespace MyApp.Models
{
    class User
    {
        public string Name { get; set; } = "";
    }
}
