using System;
using System.Linq;

class SimplexMethod
{
    static void Main()
    {
        
        double[] targetFunction = { 1, 2, 1, 2, 0, 0, 0 }; 
        double[,] constraints = {
            { 1, 1, 0, 3, 1, 0, 8 },    // x1 + x2 + 3x4 + x5 = 8
            { 2, 3, 1, 0, 0, -1, 14 },  // 2x1 + 3x2 + x3 - x6 = 14
            { 0, 1, 2, 4, 0, 0, 9 }     // x2 + 2x3 + 4x4 = 9
        };

        // Размеры матрицы
        int rows = constraints.GetLength(0);
        int cols = constraints.GetLength(1);

        PrintMatrix(constraints, rows, cols);

        while (true)
        {
            // Проверка, есть ли положительные значения в целевой функции
            if (targetFunction.All(val => val <= 0))
            {
                Console.WriteLine("Решение достигнуто");
                break;
            }

            // Нахождение разрешающего столбца (индекс максимального положительного элемента)
            int pivotColumn = Array.IndexOf(targetFunction, targetFunction.Max());

            // Вычисление разрешающей строки
            double[] ratios = new double[rows];
            for (int i = 0; i < rows; i++)
            {
                double element = constraints[i, pivotColumn];
                ratios[i] = element > 0 ? constraints[i, cols - 1] / element : double.PositiveInfinity;
            }

            int pivotRow = Array.IndexOf(ratios, ratios.Min());

            // Проверка на оптимальность
            if (ratios[pivotRow] == double.PositiveInfinity)
            {
                Console.WriteLine("Решение не ограничено.");
                return;
            }

            // Разрешающий элемент
            double pivotElement = constraints[pivotRow, pivotColumn];

            // Делим разрешающую строку на разрешающий элемент
            for (int j = 0; j < cols; j++)
            {
                constraints[pivotRow, j] /= pivotElement;
            }

            // Обновление оставшихся строк
            for (int i = 0; i < rows; i++)
            {
                if (i != pivotRow)
                {
                    double factor = constraints[i, pivotColumn];
                    for (int j = 0; j < cols; j++)
                    {
                        constraints[i, j] -= factor * constraints[pivotRow, j];
                    }
                }
            }

            // Обновление целевой функции
            double factorTarget = targetFunction[pivotColumn];
            for (int j = 0; j < cols; j++)
            {
                targetFunction[j] -= factorTarget * constraints[pivotRow, j];
            }

            PrintMatrix(constraints, rows, cols);
            Console.WriteLine("Целевая функция: " + string.Join(", ", targetFunction.Select(x => Math.Round(x, 2))));
        }

        // Определение значений x
        double[] solution = new double[cols - 1];
        for (int j = 0; j < cols - 1; j++)
        {
            // Если последний элемент в строке < 0, то переменная равна 0
            if (targetFunction[j] < 0)
            {
                solution[j] = 0;
            }
            else
            {
                // Найти строку, где переменная является базисной и значение 0, установить ее правую часть
                bool found = false;
                for (int i = 0; i < rows; i++)
                {
                    if (Math.Abs(constraints[i, j] - 1) < 1e-6 && constraints[i, j] == 1 && constraints[i, cols - 1] >= 0)
                    {
                        solution[j] = constraints[i, cols - 1];
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    solution[j] = 0;
                }
            }
        }

        Console.WriteLine("Оптимальное решение:");
        for (int i = 0; i < solution.Length; i++)
        {
            Console.WriteLine($"x{i + 1} = {solution[i]}");
        }
    }

    static void PrintMatrix(double[,] matrix, int rows, int cols)
    {
        Console.WriteLine("Матрица:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{Math.Round(matrix[i, j], 2),8}");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }
}
