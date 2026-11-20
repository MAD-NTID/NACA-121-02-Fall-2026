Random rand = new Random();
int count = 10;
int[] numbers = new int[10];

Console.WriteLine("Generated Random Numbers: ");
for(int i = 0; i < count; i++)
{
    numbers[i] = rand.Next(-100, 101);
    Console.Write($"{numbers[i]} ");
}
Console.WriteLine();

Console.WriteLine("Running Quick Sort");

// Quicksort does not return in this case, sorty is done by reference
QuickSort<int>.Sort(numbers, 0, count - 1);

Console.WriteLine("Sorted: ");
for(int i = 0; i < numbers.Length; i++)
    Console.Write($"{numbers[i]} ");

Console.WriteLine($"\n===================");

// string[] names =
// {
//     "Tony Smith", 
//     "Tony Stark",
//     "Anthony John",
//     "Marc Anthony",
//     "Bean Beenz",
//     "Amanda Desplat",
//     "Serena La Sa"  
// };

// Console.Write("Unsorted Names: ");
// foreach(string name in names)
//     Console.Write($"{name} ");

// Console.WriteLine("Now Sorting Names");

// QuickSort<string>.Sort(names, 0, count - 1);

// Console.Write("Sorted Names: ");
// foreach(string name in names)
//     Console.Write($"{name} ");

// Console.WriteLine($"\n===================");

// string[] letters =
// {
//     "A", 
//     "c",
//     "B",
//     "a",
//     "z",
//     "b",
//     "C"  
// };

// Console.Write("Unsorted Letters: ");
// foreach(string letter in letters)
//     Console.Write($"{letter} ");

// Console.WriteLine("Now Sorting Letters");

// QuickSort<string>.Sort(letters, 0, count - 1);

// Console.Write("Sorted letters: ");
// foreach(string letter in letters)
//     Console.Write($"{letter} ");