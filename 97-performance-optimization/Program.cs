using System.Text;

StringBuilder sb = new StringBuilder();
for (int i = 0; i < 100; i++)
    sb.Append(i);
Console.WriteLine("Optimized string building");
