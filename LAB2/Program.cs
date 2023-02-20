using System;
using System.Runtime.InteropServices;
using System.Text;

namespace LAB2
{
	class Program
	{
		public const int numberRow = 5;
		// Количество строк
		public const int numberCol = 4;
		// Количество столбцов
		public const int minRand = -10;
		// Минимальное значение
		public const int maxRand = 10;
		// Максимальное значение
    
		public static void Main(string[] args)
		{
			Console.InputEncoding = Encoding.Unicode;
			Console.OutputEncoding = Encoding.Unicode;
			Console.Title = "Работаем с 2-мерным массивом";
			Console.WriteLine("Исходный массив:");
			Random rnd = new Random();
			int[,] nums = new int[numberRow, numberCol];

			// Заполнение массива случайными числами
			for (int i = 0; i < numberRow; i++) {
				for (int j = 0; j < numberCol; j++) {
					nums[i, j] = rnd.Next(minRand, maxRand);
				}
			}

			// Вывод исходного массива на экран
			for (int i = 0; i < numberRow; i++) {
				for (int j = 0; j < numberCol; j++) {
					Console.Write("{0,4}", nums[i, j]);
				}
				Console.WriteLine();
			}

			//  Поиск максимального и минимального элементов
			int max = nums[0, 0], min = max;
			int max_i = 0, max_j = 0, min_i = 0, min_j = 0;
			for (int i = 0; i < numberRow; i++) {
				for (int j = 0; j < numberCol; j++) {
					if (nums[i, j] > max) {
						max = nums[i, j];
						max_i = i;
						max_j = j;

					}
					if (nums[i, j] < min) {
						min = nums[i, j];
						min_i = i;
						min_j = j;
					}
				}
			}
			Console.WriteLine();
			Console.WriteLine("Максимальный элемент: {0} на позиции [{1},{2}]", max, max_i, max_j);
			Console.WriteLine("Минимальный элемент: {0} на позиции [{1},{2}]", min, min_i, min_j);
			Console.WriteLine();
			Console.WriteLine("Массив после перемены значений максимального и минимального элементов:");

			// Замена максимального и минимального элементов
			nums[max_i, max_j] = min;
			nums[min_i, min_j] = max;

			// Вывод измененного массива на экран
			for (int i = 0; i < numberRow; i++) {
				for (int j = 0; j < numberCol; j++) {
					if (i == max_i && j == max_j)
						Console.ForegroundColor = ConsoleColor.Red;
					else if (i == min_i && j == min_j)
						Console.ForegroundColor = ConsoleColor.Green;
					else
						Console.ForegroundColor = ConsoleColor.Gray;

					Console.Write("{0,4}", nums[i, j]);
				}
				Console.WriteLine();
			}
			
			Console.WriteLine();
			
			// Посчитать (сложить) все элементы
			int sum = 0;
			for (int i = 0; i < nums.GetLength(0); i++) {
				for (int j = 0; j < nums.GetLength(1); j++) {
					sum = nums[i, j] + sum;
				}
			}
			
			Console.ForegroundColor = ConsoleColor.Yellow;
			Console.WriteLine("Количество элементов массиве: " + nums.Length);
			Console.ForegroundColor = ConsoleColor.Red;
			Console.WriteLine("Сумма элементов в массиве: " + sum);
			Console.ResetColor();
			Console.Read();
		}
	}
}