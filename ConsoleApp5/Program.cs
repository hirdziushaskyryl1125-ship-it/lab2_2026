
using System;

namespace ConsoleApp5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ВИБЕРІТЬ ЗАВДАННЯ");
            Console.WriteLine("1 - Основне завдання");
            Console.WriteLine("2 - Пошук найкоротшого шляху");
            Console.Write("Ваш вибір: ");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    MainTask();
                    break;

                case 2:
                    ShortestPathTask();
                    break;

                default:
                    Console.WriteLine("Неправильний вибір.");
                    break;
            }

            Console.WriteLine("Програму завершено.");
        }
        static void MainTask()
        {
            Console.WriteLine("Введення матриці A:");
            MyMatrix A = InputMatrix();

            Console.WriteLine("Матриця A:");
            Console.WriteLine(A);


            Console.WriteLine("Введення матриці B:");
            MyMatrix B = InputMatrix();

            Console.WriteLine("Матриця B:");
            Console.WriteLine(B);


            Console.WriteLine("Розміри матриці A:");
            Console.WriteLine("Висота: " + A.Height);
            Console.WriteLine("Ширина: " + A.Width);

            Console.WriteLine("getHeight(): " + A.getHeight());
            Console.WriteLine("getWidth(): " + A.getWidth());


            Console.Write("Введіть номер рядка для зміни елемента A: ");
            int row = int.Parse(Console.ReadLine());

            Console.Write("Введіть номер стовпчика: ");
            int col = int.Parse(Console.ReadLine());

            Console.WriteLine("Поточне значення: " + A[row, col]);

            Console.Write("Введіть нове значення: ");
            double value = double.Parse(Console.ReadLine());

            A[row, col] = value;

            Console.WriteLine("Матриця A після зміни:");
            Console.WriteLine(A);


            Console.Write("Введіть номер рядка для getElement: ");
            row = int.Parse(Console.ReadLine());

            Console.Write("Введіть номер стовпчика: ");
            col = int.Parse(Console.ReadLine());

            Console.WriteLine("Елемент: " + A.getElement(row, col));

            Console.Write("Введіть нове значення елемента: ");
            value = double.Parse(Console.ReadLine());

            A.setElement(row, col, value);

            Console.WriteLine("Матриця A після setElement:");
            Console.WriteLine(A);


            MyMatrix C = new MyMatrix(A);

            Console.WriteLine("Копія матриці A:");
            Console.WriteLine(C);


            Console.Write("Введіть кількість рядків зубчастого масиву: ");
            int rows = int.Parse(Console.ReadLine());

            double[][] jagged = new double[rows][];

            for (int i = 0; i < rows; i++)
            {
                Console.WriteLine("Введіть елементи рядка " + i + " через пробіл:");
                string[] numbers = Console.ReadLine().Split(new char[] { ' ', '\t' },StringSplitOptions.RemoveEmptyEntries);

                jagged[i] = new double[numbers.Length];

                for (int j = 0; j < numbers.Length; j++)
                {
                    jagged[i][j] = double.Parse(numbers[j]);
                }
            }

            MyMatrix D = new MyMatrix(jagged);

            Console.WriteLine("Матриця D:");
            Console.WriteLine(D);

            Console.Write("Введіть кількість рядків матриці E: ");
            rows = int.Parse(Console.ReadLine());

            string[] lines = new string[rows];

            for (int i = 0; i < rows; i++)
            {
                Console.Write("Рядок " + i + ": ");
                lines[i] = Console.ReadLine();
            }

            MyMatrix E = new MyMatrix(lines);

            Console.WriteLine("Матриця E:");
            Console.WriteLine(E);


            Console.WriteLine("Введіть матрицю F.");
            Console.WriteLine("Кожен рядок матриці вводьте з нового рядка.");
            Console.WriteLine("Для завершення введення введіть END.");

            string text = "";
            string line;

            line = Console.ReadLine();

            while (line != "END")
            {
                if (text != "")
                {
                    text += "\n";
                }

                text += line;

                line = Console.ReadLine();
            }

            MyMatrix F = new MyMatrix(text);

            Console.WriteLine("Матриця F:");
            Console.WriteLine(F);


            Console.WriteLine("A + B:");

            MyMatrix sum = A + B;

            Console.WriteLine(sum);


            Console.WriteLine("Множення матриць.");

            Console.WriteLine("Кількість рядків матриці G: " + A.Width);
            Console.WriteLine("Кількість стовпчиків матриці G введіть самостійно:");

            int gWidth = int.Parse(Console.ReadLine());

            double[,] array3 = new double[A.Width, gWidth];

            for (int i = 0; i < A.Width; i++)
            {
                for (int j = 0; j < gWidth; j++)
                {
                    Console.Write("G[" + i + "," + j + "] = ");
                    array3[i, j] = double.Parse(Console.ReadLine());
                }
            }

            MyMatrix G = new MyMatrix(array3);

            Console.WriteLine("Матриця G:");
            Console.WriteLine(G);

            MyMatrix product = A * G;

            Console.WriteLine("A * G:");
            Console.WriteLine(product);


            MyMatrix transposed = A.GetTransponedCopy();

            Console.WriteLine("Транспонована копія A:");
            Console.WriteLine(transposed);

            Console.WriteLine("Початкова матриця A:");
            Console.WriteLine(A);


            A.TransponeMe();

            Console.WriteLine("Матриця A після TransponeMe():");
            Console.WriteLine(A);


            A.TransponeMe();

            Console.WriteLine("Матриця A після повторного транспонування:");
            Console.WriteLine(A);

            Console.WriteLine("Програму завершено.");
        }

        static void ShortestPathTask()
        {
            Console.WriteLine("ПОШУК НАЙКОРОТШОГО ШЛЯХУ");

            MyMatrix pathMatrix = new MyMatrix(new double[,]
{
    {1,1,1,1,1,0,1},
    {1,0,1,0,1,0,1},
    {1,0,0,0,1,0,1},
    {1,0,1,0,1,0,1},
    {1,0,0,0,0,0,1},
    {1,1,1,1,1,1,1},
    {0,1,0,1,0,0,0},

});

            Console.WriteLine("Матриця для пошуку:");
            Console.WriteLine(pathMatrix);

            Console.WriteLine("Введіть координати початкової клітинки A:");

            Console.Write("Рядок A: ");
            int startRow = int.Parse(Console.ReadLine());

            Console.Write("Стовпчик A: ");
            int startCol = int.Parse(Console.ReadLine());

            Console.WriteLine("Введіть координати кінцевої клітинки Z:");

            Console.Write("Рядок Z: ");
            int endRow = int.Parse(Console.ReadLine());

            Console.Write("Стовпчик Z: ");
            int endCol = int.Parse(Console.ReadLine());

            FindShortestPath(pathMatrix, startRow, startCol, endRow, endCol);

            Console.WriteLine("Програму завершено.");
        }

        static void FindShortestPath(MyMatrix matrix,int startRow,int startCol,int endRow,int endCol)
        {
            int rows = matrix.Height;
            int cols = matrix.Width;

            if (startRow < 0 || startRow >= rows || startCol < 0 || startCol >= cols || endRow < 0 || endRow >= rows || endCol < 0 || endCol >= cols)
            {
                Console.WriteLine("Неправильні координати.");
                Console.WriteLine("Шляху немає.");
                return;
            }

            if (matrix[startRow, startCol] != 1 || matrix[endRow, endCol] != 1)
            {
                Console.WriteLine("Шляху немає.");
                return;
            }

            bool[,] visited = new bool[rows, cols];

            int[,] parentRow = new int[rows, cols];
            int[,] parentCol = new int[rows, cols];

            int[] queueRow = new int[rows * cols];
            int[] queueCol = new int[rows * cols];

            int head = 0;
            int tail = 0;

            queueRow[tail] = startRow;
            queueCol[tail] = startCol;
            tail++;

            visited[startRow, startCol] = true;

            parentRow[startRow, startCol] = startRow;
            parentCol[startRow, startCol] = startCol;

            int[] dr = { 1, -1, 0, 0, 1, 1, -1, -1 };
            int[] dc = { 0, 0, 1, -1, 1, -1, 1, -1 };

            while (head < tail)
            {
                int currentRow = queueRow[head];
                int currentCol = queueCol[head];
                head++;

                if (currentRow == endRow && currentCol == endCol)
                {
                    break;
                }

                for (int i = 0; i < 8; i++)
                {
                    int newRow = currentRow + dr[i];
                    int newCol = currentCol + dc[i];

                    if (newRow >= 0 && newRow < rows && newCol >= 0 && newCol < cols)
                    {
                        if (matrix[newRow, newCol] == 1 && !visited[newRow, newCol])
                        {
                            visited[newRow, newCol] = true;

                            parentRow[newRow, newCol] = currentRow;
                            parentCol[newRow, newCol] = currentCol;

                            queueRow[tail] = newRow;
                            queueCol[tail] = newCol;
                            tail++;
                        }
                    }
                }
            }

            if (!visited[endRow, endCol])
            {
                Console.WriteLine("Шляху немає.");
                return;
            }

            int[] pathRow = new int[rows * cols];
            int[] pathCol = new int[rows * cols];

            int count = 0;

            int r = endRow;
            int c = endCol;

            while (r != startRow || c != startCol)
            {
                pathRow[count] = r;
                pathCol[count] = c;
                count++;

                int previousRow = parentRow[r, c];
                int previousCol = parentCol[r, c];

                r = previousRow;
                c = previousCol;
            }

            pathRow[count] = startRow;
            pathCol[count] = startCol;
            count++;

            Console.WriteLine("Кількість клітинок у шляху: " + count);

            Console.WriteLine("Координати шляху:");

            for (int i = count - 1; i >= 0; i--)
            {
                Console.Write("(" + pathRow[i] + "," + pathCol[i] + ") ");

            }

            Console.WriteLine();
        }
        static MyMatrix InputPathMatrix()
        {
            Console.WriteLine("Виберіть конструктор:");
            Console.WriteLine("1 - double[,]");
            Console.WriteLine("2 - double[][]");
            Console.WriteLine("3 - string[]");
            Console.WriteLine("4 - string");

            int choice = int.Parse(Console.ReadLine());

            Console.Write("Введіть кількість рядків: ");
            int rows = int.Parse(Console.ReadLine());

            Console.Write("Введіть кількість стовпчиків: ");
            int cols = int.Parse(Console.ReadLine());

            string[] lines = new string[rows];

            for (int i = 0; i < rows; i++)
            {
                Console.WriteLine("Введіть рядок " + i + " (0 і 1 через пробіл):");
                lines[i] = Console.ReadLine();
            }

            switch (choice)
            {
                case 1:
                    double[,] array = new double[rows, cols];

                    for (int i = 0; i < rows; i++)
                    {
                        string[] numbers = lines[i].Split(new char[] { ' ', '\t' },StringSplitOptions.RemoveEmptyEntries);

                        for (int j = 0; j < cols; j++)
                        {
                            array[i, j] = double.Parse(numbers[j]);
                        }
                    }

                    return new MyMatrix(array);

                case 2:
                    double[][] jagged = new double[rows][];

                    for (int i = 0; i < rows; i++)
                    {
                        string[] numbers = lines[i].Split(new char[] { ' ', '\t' },StringSplitOptions.RemoveEmptyEntries);

                        jagged[i] = new double[numbers.Length];

                        for (int j = 0; j < numbers.Length; j++)
                        {
                            jagged[i][j] = double.Parse(numbers[j]);
                        }
                    }

                    return new MyMatrix(jagged);

                case 3:
                    return new MyMatrix(lines);

                case 4:
                    string text = string.Join("\n", lines);
                    return new MyMatrix(text);

                default:
                    throw new ArgumentException("Неправильний вибір конструктора.");
            }
        }

        static MyMatrix InputMatrix()
        {
            Console.Write("Введіть кількість рядків: ");
            int rows = int.Parse(Console.ReadLine());

            Console.Write("Введіть кількість стовпчиків: ");
            int cols = int.Parse(Console.ReadLine());

            string[] lines = new string[rows];

            for (int i = 0; i < rows; i++)
            {
                Console.WriteLine("Введіть рядок " + i + " (" + cols + " чисел через пробіл):");

                lines[i] = Console.ReadLine();
            }

            return new MyMatrix(lines);
        }
    }
}