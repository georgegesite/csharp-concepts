using Microsoft.Extensions.Logging;

// A logging provider decides where messages go. AddConsole sends them to the console, and
// CreateLogger<Program> assigns a category based on the Program type. LogInformation marks the
// message with the Information severity.
using var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
var logger = loggerFactory.CreateLogger<Program>();
logger.LogInformation("Log message");
