int count = 1;
// while checks first, so the body can run zero times. count++ moves the loop toward the point
// where the condition is false.
while (count <= 5)
{
    Console.WriteLine($"Count: {count}");
    count++;
}

// Do-while version
int number = 1;
// do-while checks after the body, so it runs at least once even if the condition starts out
// false.
do
{
    Console.WriteLine($"Number: {number}");
    number++;
} while (number <= 3);
