// This pipeline groups rows by region, sums Amount within each group, then projects one anonymous
// object per region with its key and total. Both rows are in region A, so the output is A: 300.

var data = new[] { new { Region = "A", Amount = 100 }, new { Region = "A", Amount = 200 } };
var result = data.GroupBy(d => d.Region).Select(g => new { g.Key, Total = g.Sum(x => x.Amount) });
Console.WriteLine(string.Join(", ", result.Select(r => $"{r.Key}: {r.Total}")));
