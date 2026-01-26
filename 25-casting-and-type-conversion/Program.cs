// Implicit (Automatic) Conversion
int smallNumber = 100;
double largeNumber = smallNumber;
Console.WriteLine($"Implicit: {largeNumber}");

// Explicit Conversion (Casting)
double decimalValue = 9.81;
int integerValue = (int)decimalValue;
Console.WriteLine($"Casting: {integerValue}");
// Data is lost (9.81 becomes 9)

// Parse Method
string textNumber = "42";
int parsedNumber = int.Parse(textNumber);
Console.WriteLine($"Parse: {parsedNumber}");

// TryParse Method
string badText = "hello";
int result;
bool success = int.TryParse(badText, out result);
Console.WriteLine($"TryParse Success: {success}");

// Convert Class
string anotherText = "99";
int convertedNumber = Convert.ToInt32(anotherText);
Console.WriteLine($"Convert: {convertedNumber}");
