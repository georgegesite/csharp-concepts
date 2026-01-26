using Microsoft.Extensions.Configuration;

var config = new ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string?> { ["Key"] = "Value" })
    .Build();
Console.WriteLine(config["Key"]);
