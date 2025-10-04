public class Span
{
    public static class BadExample
    {
        public static void Run()
        {
            int[] numbers = { 1, 2, 3, 4, 5 };
            int[] subset = numbers.Skip(1).Take(2).ToArray(); // Creates a NEW array {2, 3}

            Console.WriteLine(subset[0]);
        }
    }

    public static class GoodExample
    {
        public static void Run()
        {
            Span<int> numbers = stackalloc int[] { 1, 2, 3, 4 };
            var slice = numbers.Slice(1, 2);  // Just a "view" of {2, 3} - NO copying!
            Console.WriteLine(slice[0]);
        }
    }

    public static class GoodExample2
    {
        public static void Run()
        {
            // Parse part of a string efficiently
            string text = "Hello, World!";
            ReadOnlySpan<char> hello = text.AsSpan(0, 5); // "Hello" - no string copy!
            Console.WriteLine(hello);

            // Work with part of an array
            int[] data = {10, 20, 30, 40, 50};
            Span<int> middle = data.AsSpan(1, 3); // View of {20, 30, 40}
            middle[0] = 99; // Changes the original array!
            // data is now {10, 99, 30, 40, 50}
            Console.WriteLine(data[1]);
        }
    }
}