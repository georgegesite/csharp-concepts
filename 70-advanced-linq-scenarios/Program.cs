var data = new[] { new { Region = "A", Amount = 100 }, new { Region = "A", Amount = 200 } };
var result = data.GroupBy(d => d.Region).Select(g => new { g.Key, Total = g.Sum(x => x.Amount) });
Console.WriteLine(string.Join(", ", result.Select(r => $"{r.Key}: {r.Total}")));
