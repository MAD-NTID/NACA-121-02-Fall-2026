// ======================================================
// DEMO 1: Traditional Method vs Lambda Expression
// ======================================================

Console.WriteLine("DEMO 1: Traditional Method vs Lambda");

// Traditional method
int Square(int number)
{
    return number * number;
}

Console.WriteLine(Square(5));

// Lambda expression
// Func<input type, return type>
// The first <int is input type, the second int> is output type
Func<int, int> square = (int number) => number * number;

Console.WriteLine(square(5));

// Both produce the same result.
// A lambda allows us to define an anonymous function.

Console.WriteLine();

// ======================================================
// DEMO 2: Expression Lambda
// ======================================================

Console.WriteLine("DEMO 2: Expression Lambda");

// An expression lambda contains a single expression.
// The result of the expression is automatically returned.

// One parameter
Func<int, int> doubleNumber = number => number * 2;

// Two parameters
// 1st int is a, 2nd int is b, 3rd int is out result from a + b
Func<int, int, int> add = (a, b) => a + b;

// Different input and return types
Func<int, bool> isEven = number => number % 2 == 0;

// Traditional Approach with Method
bool IsEven(int number)
{
    return number % 2 == 0;
}

// No parameters
Func<string> getMessage = () => "Hello World";

Console.WriteLine(doubleNumber(10));
Console.WriteLine(add(10, 20));
Console.WriteLine(isEven(8));
Console.WriteLine(isEven(7));
Console.WriteLine(getMessage());

Console.WriteLine();

// ======================================================
// DEMO 3: Lambda Using var
// ======================================================

Console.WriteLine("DEMO 3: Lambda Using var");

// Explicit delegate type
Func<double, double> half = number => number / 2;

// Using var allows C# to infer the delegate type.
// Notice that we explicitly specify the parameter type.
// var determine the data type a variable is
var triple = (int number) => number * 3;

var multiply = (int a, int b) => a * b;

var isPositive = (int number) => number > 0;

Console.WriteLine(half(20));
Console.WriteLine(triple(10));
Console.WriteLine(multiply(5, 4));
Console.WriteLine(isPositive(-5));

Console.WriteLine();

// ======================================================
// DEMO 4: Statement Lambda
// ======================================================

Console.WriteLine("DEMO 4: Statement Lambda");

// A statement lambda uses curly braces.
// It allows us to execute multiple statements.
// When a return value is expected, use the return keyword.

Func<double, double> calculateFinalPrice = price =>
{
    double taxRate = 0.08;
    double tax = price * taxRate;
    double finalPrice = price + tax;

    return finalPrice;
};

Console.WriteLine($"Final Price for $100 including taxes is {calculateFinalPrice(100):C}");

// Statement lambda using conditional statements

Func<double, string> getLetterGrade = grade =>
{
    if (grade >= 90)
        return "A";
    else if (grade >= 80)
        return "B";
    else if (grade >= 70)
        return "C";
    else if (grade >= 60)
        return "D";
    else
        return "F";
};

Console.WriteLine($"The letter grade for grade 95 is {getLetterGrade(95)}");
Console.WriteLine($"The letter grade for grade 82 is {getLetterGrade(82)}");
Console.WriteLine($"The letter grade for grade 55 is {getLetterGrade(55)}");

Console.WriteLine();

// ======================================================
// DEMO 5: Statement Lambda with a Loop
// ======================================================

Console.WriteLine("DEMO 5: Statement Lambda with a Loop");

// A lambda can contain loops just like a traditional method.

Func<int[], int> calculateSum = numbers =>
{
    int sum = 0;

    foreach (int number in numbers)
    {
        sum += number;
    }

    return sum;
};

int[] values = { 10, 20, 30, 40, 50 };

Console.WriteLine($"Sum of all numbers 10, 20, 30, 40, 50 is {calculateSum(values)}");

// Statement lambda using var
// This one shows that you can have a Lambda Statement stored in a var variable to be used later
// Conceptually a Func<>
var calculateFactorial = (int number) =>
{
    int result = 1;

    for (int i = 1; i <= number; i++)
    {
        result *= i;
    }

    return result;
};

Console.WriteLine($"5! = {calculateFactorial(5)}");

Console.WriteLine();

// ======================================================
// DEMO 6: Func
// ======================================================

Console.WriteLine("DEMO 6: Func");

// Func is used when a return value is expected.
// The last generic type is ALWAYS the return type.

// No input, returns a string
Func<string> getCourse = () => "NACA-121";

// One integer input, returns a boolean if grade is above 75
Func<int, bool> isPassing = grade => grade >= 75;

// Two integer inputs, returns an integer
Func<int, int, int> subtract = (a, b) => a - b;

// Two different input types, returns a double
Func<double, int, double> calculateTotal =
    (price, quantity) => price * quantity;

Console.WriteLine(getCourse());
Console.WriteLine($"Is grade 85 passing? {isPassing(85)}");
Console.WriteLine($"Subtract 5 from 20 is {subtract(20, 5)}");
Console.WriteLine($"Total: {calculateTotal(9.99, 3):C}");

Console.WriteLine();

// ======================================================
// DEMO 7: Action
// ======================================================

Console.WriteLine("DEMO 7: Action");

// Action is used when no return value is expected.
// All generic types represent input parameters.
// Action is similar to a void method, run the code and returns nothing

// No parameters
Action printWelcome = () => Console.WriteLine("Welcome!");

// One parameter
Action<string> greet = name =>
    Console.WriteLine($"Hello, {name}!");

// Two parameters
Action<string, int> printStudentGrade = (name, grade) =>
    Console.WriteLine($"{name}: {grade}%");

printWelcome();
greet("John");
printStudentGrade("Peter", 95);

// Action using a statement lambda

Action<string, double> printReceipt = (item, price) =>
{
    Console.WriteLine("====================");
    Console.WriteLine("      RECEIPT");
    Console.WriteLine("====================");
    Console.WriteLine($"Item: {item}");
    Console.WriteLine($"Price: {price:C}");
    Console.WriteLine("====================");
};

printReceipt("Keyboard", 49.99);

Console.WriteLine();

// ======================================================
// DEMO 8: Func vs Action
// ======================================================

Console.WriteLine("DEMO 8: Func vs Action");

// Func returns a value that can be stored or reused.

Func<int, int, int> calculateSumOfTwo = (a, b) => a + b;

int result = calculateSumOfTwo(10, 20);

Console.WriteLine(result);

// Action performs a task but does not return a value.

Action<int, int> printSum = (a, b) =>
    Console.WriteLine(a + b);

printSum(10, 20);

// This would NOT work because Action does not return
// a value.

// int anotherResult = printSum(10, 20);

Console.WriteLine();


// ======================================================
// DEMO 9: Lambda Best Practices
// ======================================================

Console.WriteLine("DEMO 9: Lambda Best Practices");

// Poor readability:
// What does this lambda actually calculate?

Func<double, double, double> f = (x, y) => x - (x * y);

// Better readability:
// Use descriptive variable and parameter names.

Func<double, double, double> calculateDiscountedPrice =
    (originalPrice, discountRate) =>
        originalPrice - (originalPrice * discountRate);

Console.WriteLine(
    $"Discounted Price: {calculateDiscountedPrice(100, 0.20):C}"
);

// Keep lambdas short and focused on a single task.
// If a lambda becomes too complex, consider using
// a traditional method or a separate class.

Console.WriteLine();


// ======================================================
// DEMO 10: Practical Application - Shopping Cart
// ======================================================

Console.WriteLine("DEMO 10: Shopping Cart");

// Use Func to perform calculations.
// Use Action to display information.

Func<double, int, double> getSubtotal =
    (price, quantity) => price * quantity;

Func<double, double> getTax =
    subtotal => subtotal * 0.08;

Func<double, double, double> getTotal =
    (subtotal, tax) => subtotal + tax;

Action<string, double> printLine =
    (description, amount) =>
        Console.WriteLine($"{description}: {amount:C}");

// Product information
string product = "Computer Monitor";
double unitPrice = 199.99;
int quantity = 2;

// Perform calculations using Func
double subtotal = getSubtotal(unitPrice, quantity);
double salesTax = getTax(subtotal);
double total = getTotal(subtotal, salesTax);

// Display information using Action
Console.WriteLine($"Product: {product}");
Console.WriteLine($"Quantity: {quantity}");

printLine("Unit Price", unitPrice);
printLine("Subtotal", subtotal);
printLine("Sales Tax", salesTax);
printLine("Total", total);