using System.Collections.Concurrent;

public class QuickSort<T>
{
    public static void Sort(T[] unsorted, int low, int high)
    {
        // Base Case
        if(low >= high || low < 0)
            return ; // do nothing

        int pivotIndex = Partition(unsorted, low, high);

        // Recursively do the left side
        Sort(unsorted, low, pivotIndex - 1);

        // Recursively do the right side
        Sort(unsorted, pivotIndex + 1, high);
    }

    private static int Partition(T[] unsorted, int low, int high)
    {
        // Selects the last element as the pivot
        T pivot = unsorted[high];

        // Tracks the boundary of elements less than or equal to the pivot
        int i = low - 1;

        Comparer<T> compare = Comparer<T>.Default;

        for(int j = low; j < high; j++)
        {
            // Compare and move values less than the pivot to the left
            if(compare.Compare(unsorted[j], pivot) <= 0)
            {
                i++;
                Swap(unsorted, i, j);
            }
        }

        // Move the pivot to the correct position
        i++;
        Swap(unsorted, i, high);

        return i;
    }

    private static void Swap(T[] unsorted, int from, int to)
    {
        // Temporarily hold the value at position 0
        T temp = unsorted[from];

        unsorted[from] = unsorted[to];
        unsorted[to] = temp;

        // Alternative way to swap values using C# tuple
        // (unsorted[to], unsorted[from]) = (unsorted[from], unsorted[to]);
    }
}