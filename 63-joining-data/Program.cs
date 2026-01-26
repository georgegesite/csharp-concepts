var people = new[] { new { Id = 1, Name = "Alice" } };
var jobs = new[] { new { Id = 1, Job = "Developer" } };
var result = people.Join(jobs, p => p.Id, j => j.Id, (p, j) => $"{p.Name}: {j.Job}");
Console.WriteLine(string.Join(", ", result));
