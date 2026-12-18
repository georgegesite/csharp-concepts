var people = new[] { new { Id = 1, Name = "Alice" } };
var jobs = new[] { new { Id = 1, Job = "Developer" } };
// Join is an inner join. p => p.Id and j => j.Id choose the keys to match. (p, j) => ... creates
// one result for each matching pair. Rows without a matching key are skipped.
var result = people.Join(jobs, p => p.Id, j => j.Id, (p, j) => $"{p.Name}: {j.Job}");
Console.WriteLine(string.Join(", ", result));
