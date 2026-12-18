// Namespaces group related types and distinguish names across a codebase. This using lets the
// program write User instead of MyApp.Models.User.
using MyApp.Models;

User user = new User { Name = "Alice" };
Console.WriteLine(user.Name);

// This example declares the namespace in Program.cs. The User class can move to a separate source
// file while keeping the same namespace.
namespace MyApp.Models
{
    class User
    {
        public string Name { get; set; } = "";
    }
}
