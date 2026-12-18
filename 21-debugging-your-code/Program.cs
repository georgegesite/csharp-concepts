int GetAverage(int total, int count)
{
    // Set a breakpoint on the division line to pause inside GetAverage. Inspect total and count,
    // then step over the division and inspect average. With 9 and 4, two int operands yield 2
    // because integer division drops the fractional part.
    int average = total / count;
    return average;
}

int sum = 9;
int students = 4;
int finalAvg = GetAverage(sum, students);

Console.WriteLine($"Average: {finalAvg}");
