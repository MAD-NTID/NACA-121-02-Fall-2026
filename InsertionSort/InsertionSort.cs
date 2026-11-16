using System.Linq.Expressions;

public class InsertionSort<T>
{
    public static T[] Sort(T[] unsorted)
    {
        for(int i = 1; i < unsorted.Length; i++)
        {
            // Retain the current outer element
            T outer = unsorted[i];

            // Define a counter for the inner loop with the current outer loop value
            int j = i;

            for(; j > 0 && IsGreater(unsorted[j-1], outer); j--)
                // Shift the element one position to the right
                unsorted[j] = unsorted[j-1];

            unsorted[j] = outer;            
        }

        return unsorted;
    }

    private static bool IsSorted(T[] elements, bool ascending = true)
    {
        Comparer<T> comparer = Comparer<T>.Default;

        // Iterate the elements to check for sorted array
        for(int i = 1; i < elements.Length; i++)
            if(comparer.Compare(elements[i], elements[i - 1]) < 0)
                return false;

        return true;
    }

    private static bool IsGreater(T element1, T element2)
    {
        /*
            The Comparer class returns:
                Negative if element1 is less than element2
                Zero if both elements are equal
                Positive if element 1 is greater than element2
        */
        return Comparer<T>.Default.Compare(element1, element2) > 0;
    }
}