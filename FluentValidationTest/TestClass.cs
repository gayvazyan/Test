namespace ValidationTest
{
    public static class TestClass
    {
        public static int Run()
        {
            Thread currentThread = Thread.CurrentThread;
            return currentThread.ManagedThreadId;
        }

        public static void Print(string test)
        {
            Console.WriteLine(test);
        }

    }
}
