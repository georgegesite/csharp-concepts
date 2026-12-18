// Implicit (Automatic) Conversion
int smallNumber = 100;
// The compiler allows int to double without a cast. Every int value can be represented exactly as
// a double.
double largeNumber = smallNumber;
Console.WriteLine($"Implicit: {largeNumber}");

// Explicit Conversion (Casting)
double decimalValue = 9.81;
// The explicit cast truncates toward zero, so 9.81 becomes 9.
int integerValue = (int)decimalValue;
Console.WriteLine($"Casting: {integerValue}");
// Data is lost (9.81 becomes 9)

// Parse Method
string textNumber = "42";
// Parse expects a valid number and can throw on invalid input. TryParse reports failure with
// false, so it is useful when input may be malformed.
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
