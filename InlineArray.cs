public class InlineArray
{
    // Normal way (array is a separate object)
    struct NormalBuffer { //Struct is still made on Stack
        public int[] Data; // This is just a reference (8 bytes) on the Heap
    }

    // Fixed way (array data is inline)
    unsafe struct Buffer {
        public fixed int Data[8]; // This is 32 bytes (8 * 4) of actual data on the Stack
    }
        

    public static void Run()
    {
        unsafe
        {
            Buffer buffer = new Buffer();

            // Must use inside unsafe block
            buffer.Data[0] = 42;
            buffer.Data[1] = 100;

            Console.WriteLine(buffer.Data[1]);
        }
    }
}