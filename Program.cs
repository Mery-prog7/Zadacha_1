using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        //автоматическое создание тестового файла
        CreateTestFile();

        try
        {
            string filePath = "input.txt";

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Файл '{filePath}' не существует!");
                return;
            }

            // Чтение всех строк из файла
            string[] allLines = File.ReadAllLines(filePath);

            Console.WriteLine($"Прочитано строк из файла: {allLines.Length}");

            // Убираем только полностью пустые строки
            string[] lines = allLines
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .ToArray();

            Console.WriteLine($"Строк после фильтрации: {lines.Length}");

            if (lines.Length == 0)
            {
                Console.WriteLine("Файл пуст!");
                return;
            }

           
            ProcessData(lines);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }

    
    static void CreateTestFile()
    {
        string filePath = "input.txt";

        if (!File.Exists(filePath))
        {
            string[] content = {
                "3",
                "1 0 0",
                "0 1 0",
                "0 0 1",
                "2 3 4"
            };

            File.WriteAllLines(filePath, content);
            Console.WriteLine($"Создан тестовый файл: {filePath}");
        }
    }

    static void ProcessData(string[] lines)
    {
        int N = int.Parse(lines[0].Trim());
        Console.WriteLine($"Размерность пространства: {N}");

        if (lines.Length < 1 + N + 1)
        {
            Console.WriteLine($"Недостаточно данных в файле! Ожидалось: {1 + N + 1} строк, получено: {lines.Length}");
            return;
        }

        // Динамическое выделение памяти для матрицы G (под конкретный N)
        double[,] G = new double[N, N];

        // Чтение матрицы метрического тензора G (следующие N строк)
        for (int i = 0; i < N; i++)
        {
            string line = lines[1 + i].Trim();
            string[] elements = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            if (elements.Length != N)
            {
                Console.WriteLine($"Ошибка: в строке {i + 1} ожидалось {N} элементов, но получено {elements.Length}");
                return;
            }

            for (int j = 0; j < N; j++)
            {
                G[i, j] = double.Parse(elements[j]);
            }
        }

        // Чтение вектора x (последняя строка)
        string vectorLine = lines[1 + N].Trim();
        string[] vectorElements = vectorLine.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

        if (vectorElements.Length != N)
        {
            Console.WriteLine($"Ошибка: в векторе ожидалось {N} элементов, но получено {vectorElements.Length}");
            return;
        }

        double[] x = new double[N];
        for (int i = 0; i < N; i++)
        {
            x[i] = double.Parse(vectorElements[i]);
        }

        if (!IsSymmetric(G))
        {
            Console.WriteLine("Ошибка: матрица метрического тензора не симметрична!");
            return;
        }

        // Вычисление длины вектора
        double length = CalculateVectorLength(G, x);
        Console.WriteLine($"\nДлина вектора: √(x x G x x^T) = {length:F6}");
    }

    //IsSymmetric - проверяет, что матрица симметрична(зеркальна относительно диагонали)
    static bool IsSymmetric(double[,] matrix)
    {
        int n = matrix.GetLength(0);
        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                if (Math.Abs(matrix[i, j] - matrix[j, i]) > 1e-10)
                    return false;
            }
        }
        return true;
    }

    static double CalculateVectorLength(double[,] G, double[] x)
    {
        int n = x.Length;
        double[] temp = new double[n];
        for (int i = 0; i < n; i++)
        {
            temp[i] = 0;
            for (int j = 0; j < n; j++)
            {
                temp[i] += G[i, j] * x[j];
            }
        }

        double dotProduct = 0;
        for (int i = 0; i < n; i++)
        {
            dotProduct += x[i] * temp[i];
        }

        return Math.Sqrt(dotProduct);
    }
}