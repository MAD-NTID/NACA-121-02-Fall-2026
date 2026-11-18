public class MergeSort<T>
{
    public static T[] Sort(T[] unsorted)
    {
        // Base case - if the size of unsorted element is 1, then return T[] unsorted
        if(unsorted.Length == 1)
            return unsorted;

        // Find the midpoint of T[] unsorted
        int midpoint = unsorted.Length / 2;

        // Create the left and the right portion of the divided array
        T[] left = Copy(unsorted, 0, midpoint);
        T[] right = Copy(unsorted, midpoint, unsorted.Length);

        // Do recursion on both left, and right
        left = Sort(left);
        right = Sort(right);

        // Finally, we merge (all this will happen as the recursion stacks reverses)
        return Merge(left, right);
    }

    private static T[] Merge(T[] a, T[] b)
    {
        T[] merged = new T[a.Length + b.Length];

        // Index controllers for each array set a, b, and the sorted array
        int indexA = 0, indexB = 0, indexSorted = 0;

        //  Compare
        Comparer<T> comparer = Comparer<T>.Default;

        // The actual merge happens now...
        while(indexA < a.Length && indexB < b.Length)
        {
            if(comparer.Compare(a[indexA], b[indexB]) <= 0)
                merged[indexSorted ++] = a[indexA ++];
            else
                merged[indexSorted ++] = b[indexB ++];
        }

        // Copy the remaining elements for either left or right
        while(indexA < a.Length)
            merged[indexSorted ++] = a[indexA ++];

        while(indexB < b.Length)
            merged[indexSorted ++] = b[indexB ++];

        return merged;
    }

    //              [0, 3, 5, 1, 9],     0,             3
    private static T[] Copy(T[] unsorted, int startLength, int endLength)
    {
        // Subtract endlength from startlength to get the 
        // size of the new copy array

        //                  3       -   0 = 3
        T[] copy = new T[endLength - startLength];

        int index = 0;  //  the actual pointer for each element

        // Use the start length as the i counter
        // Use the end length as the stop for counter 
        //              0              3
        for(int i = startLength; i < endLength; i++)
            copy[index ++] = unsorted[i];

        // [0, 3, 5]
        return copy;
    }
}