namespace pr11a
{
   
        internal class Program
        {
            static void Main()
            {
                Console.Write("1.Введите число для вычисления факториала: ");
                int n1 = int.Parse(Console.ReadLine());
                Console.WriteLine($"Факториал {n1} = {Factorial(n1)}");

                static int Factorial(int n)
                {
                    if (n <= 1) return 1;
                    return n * Factorial(n - 1);
                }


                Console.Write("\n2.Введите номер числа Фибоначчи: ");
                int n2 = int.Parse(Console.ReadLine());
                Console.WriteLine($"Число Фибоначчи F({n2}) = {Fibonacci(n2)}");

                static int Fibonacci(int n)
                {
                    if (n <= 1) return n;
                    return Fibonacci(n - 1) + Fibonacci(n - 2);
                }

                Console.WriteLine("\n3.Введите элементы массива через пробел:");
                string[] input = Console.ReadLine().Split(' ');
                int[] arr = new int[input.Length];
                for (int i = 0; i < input.Length; i++)
                {
                    arr[i] = int.Parse(input[i]);
                }
                Console.WriteLine($"Максимальное значение в массиве: {FindMax(arr)}");

                static int FindMax(int[] arr, int index = 0)
                {
                    if (index == arr.Length - 1) return arr[index];

                    int current = arr[index];
                    int nextMax = FindMax(arr, index + 1);

                    return current > nextMax ? current : nextMax;
                }
            }
        }
    }

