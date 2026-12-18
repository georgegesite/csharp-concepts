// This program makes two decisions. The outer if checks whether input can be parsed. The inner if
// / else if chain picks one grade for a parsed score.

Console.Write("Enter your score: ");
if (int.TryParse(Console.ReadLine(), out int score))
{
    char grade;
    // The first true condition wins. Check higher cutoffs first because a score of 95 also meets
    // every lower cutoff.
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
