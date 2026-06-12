namespace ConsoleApp49
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = new int[12];
            arr[0] = 1;
            arr[1] = 2;
            arr[2] = 3;
            arr[3] = 4;
            arr[4] = 5;
            arr[5] = 6;
            arr[6] = 7;
            arr[7] = 8;
            arr[8] = 9;
            arr[9] = 10;
            arr[10] = 11;
            arr[11] = 12;

            Move_Right(arr);
            Console.WriteLine("======================");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine(arr[i]);
            }
            int[] result;
            int[] arr2 = new int[4];
            arr2[0] = 1;
            arr2[1] = 9;
            arr2[2] = 9;
            arr2[3] = 9;

            Console.WriteLine("Arr2 ====================");
            PrintArr(arr2);
            result =ArrToNumPlus1(arr2);
            Console.WriteLine("Result ====================");
            PrintArr(result);
           ;

        }
        public static void PrintArr(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine(arr[i]);
            }
        }

        public static void Move_Right(int[] arr)
        {
            int last = arr[arr.Length - 1];

            for (int i = arr.Length - 1; i > 0; i--)
            {
                arr[i] = arr[i - 1];
            }
            arr[0] = last;
        }


        public static int[] ArrToNumPlus1(int[] arr)
        {
            int[] temp = new int[arr.Length + 1];
            int carry = 0;
            if (arr[arr.Length - 1] + 1 < 10)
                temp[temp.Length - 1] = arr[arr.Length - 1] + 1;
            else
            {
                temp[temp.Length - 1] = 0;
                carry = 1;
            }
            for (int i = arr.Length - 2; i >= 0; i--)
            {
                if (arr[i] + carry < 10)
                {
                    temp[i + 1] = arr[i] + carry;
                    carry = 0;
                }
                else
                {
                    temp[i + 1] = 0;
                    carry = 1;
                }
            }
            temp[0] = carry;
            return temp;
        }
    }
}
