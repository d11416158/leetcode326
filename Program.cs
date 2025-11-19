namespace leetcode326
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter an integer ti check if it is a power of three");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(IsPowerOfThree(a) ? "是3的幂" : "不是3的幂");
        }

        // 修正：將 IsPowerOfThree 方法移出 Main 方法，並設為 static
        public static bool IsPowerOfThree(int n)
        {
            do
            {
                if (n < 0)
                {
                    return false;
                }
                else if (n == 1)
                {
                    return true;
                }
                else if (n % 3 == 0)
                {
                    n = n / 3;
                }
                else
                {
                    return false;
                }
            } while (true);
        }
    }
}