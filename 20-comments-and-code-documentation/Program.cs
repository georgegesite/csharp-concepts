// Use // for a brief explanation and /* ... */ when a comment spans lines. On API members, ///
// XML documentation describes contracts for IntelliSense and generated docs. This example uses it
// to show the syntax.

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
