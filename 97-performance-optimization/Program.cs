using System.Text;

// Strings are immutable, so repeated concatenation in a loop can create many intermediate strings
// and copy earlier characters repeatedly. StringBuilder accumulates text in a mutable buffer.
// Call ToString() to retrieve it. This example prints only a status message.
StringBuilder sb = new StringBuilder();
for (int i = 0; i < 100; i++)
    sb.Append(i);
Console.WriteLine("Optimized string building");
