Console.Write("Enter your score: ");
if (int.TryParse(Console.ReadLine(), out int score))
{
    char grade;
    if (score >= 90)
        grade = 'A';
    else if (score >= 80)
        grade = 'B';
    else if (score >= 70)
        grade = 'C';
    else if (score >= 60)
        grade = 'D';
    else
        grade = 'F';

    Console.WriteLine($"Your grade is: {grade}");
}
else
{
    Console.WriteLine("Invalid score entered.");
}
