// Naming conventions make code easier to scan. PascalCase capitalizes each word, as in
// GetStudentCount. camelCase starts lowercase, as in studentCount. An interface name usually
// starts with I.

// PascalCase for Methods and Properties
int GetStudentCount()
{
    // camelCase for Variables
    int studentCount = 0;

    // MAX_COUNT illustrates an uppercase style. The .NET naming convention for constants is
    // PascalCase, such as MaxCount. Follow the conventions of the project you are editing.
    const int MAX_COUNT = 500;

    return studentCount;
}

Console.WriteLine($"Student count: {GetStudentCount()}");

// Interface naming convention - starts with 'I'
interface IStudentsInterface { }
