int GetAverage(int total, int count)
{
    int average = total / count;
    return average;
}

int sum = 9;
int students = 4;
int finalAvg = GetAverage(sum, students);

Console.WriteLine($"Average: {finalAvg}");
