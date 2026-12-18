using Microsoft.Extensions.Configuration;

// Configuration providers expose settings as key-value pairs. This builder loads values from an
// in-memory dictionary and builds a configuration object. The same key lookup can read values
// from other providers, such as environment variables.
var config = new ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string?> { ["Key"] = "Value" })
    .Build();
Console.WriteLine(config["Key"]);
