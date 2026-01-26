// Single-line comment
int studentID = 1001;

/* This is a multi-line comment
   It's used for longer explanations
   or temporarily disabling
   blocks of code. */

/// <summary>
/// This is an XML documentation comment.
/// It appears as helpful documentation.
/// </summary>
void ProcessStudentData(int id)
{
    // Process the student ID
    Console.WriteLine($"Processing student: {id}");
}

ProcessStudentData(studentID);
