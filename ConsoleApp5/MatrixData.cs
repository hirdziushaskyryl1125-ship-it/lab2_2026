
using System;
using System.Text;
using System.Globalization;

namespace ConsoleApp5
{
    public partial class MyMatrix
    {
        private double[,] data;

        public MyMatrix(MyMatrix other)
        {
            data = new double[other.Height, other.Width];

            for (int i = 0; i < other.Height; i++)
            {
                for (int j = 0; j < other.Width; j++)
                {
                    data[i, j] = other.data[i, j];
                }
            }
        }

        public MyMatrix(double[,] array)
        {
            data = new double[array.GetLength(0), array.GetLength(1)];

            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    data[i, j] = array[i, j];
                }
            }
        }

        public MyMatrix(double[][] array)
        {
            if (array == null || array.Length == 0) throw new ArgumentException("Масив порожній.");

            int rows = array.Length;
            int cols = array[0].Length;

            for (int i = 0; i < rows; i++)
            {
                if (array[i] == null || array[i].Length != cols) throw new ArgumentException("Масив не є прямокутним.");
            }

            data = new double[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    data[i, j] = array[i][j];
                }
            }
        }

        public MyMatrix(string[] lines)
        {
            if (lines == null || lines.Length == 0) throw new ArgumentException("Масив рядків порожній.");

            string[][] numbers = new string[lines.Length][];
            int cols = -1;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i] == null) throw new ArgumentException("Рядок порожній.");

                numbers[i] = lines[i].Split(new char[] { ' ', '\t' },StringSplitOptions.RemoveEmptyEntries);

                if (numbers[i].Length == 0) throw new ArgumentException("Рядок не містить чисел.");

                if (cols == -1)
                {
                    cols = numbers[i].Length;
                }
                else if (numbers[i].Length != cols) throw new ArgumentException("Матриця не є прямокутною.");
            }

            data = new double[lines.Length, cols];

            for (int i = 0; i < lines.Length; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    data[i, j] = double.Parse(numbers[i][j],CultureInfo.InvariantCulture);
                }
            }
        }

        public MyMatrix(string text) : this(text.Split(new char[] { '\n', '\r' },StringSplitOptions.RemoveEmptyEntries)){}

        public int Height
        {
            get 
            { 
                return data.GetLength(0); 
            }
        }
        public int Width
        {
            get
            { 
                return data.GetLength(1); 
            }
        }

        public int getHeight()
        {
            return Height;
        }

        public int getWidth()
        {
            return Width;
        }

        public double this[int row, int col]
        {
            get
            {
                return data[row, col];
            }
            set
            {
                data[row, col] = value;
            }
        }

        public double getElement(int row, int col)
        {
            return data[row, col];
        }

        public void setElement(int row, int col, double value)
        {
            data[row, col] = value;
        }

        public override string ToString()
        {
            StringBuilder result = new StringBuilder();

            for (int i = 0; i < Height; i++)
            {
                for (int j = 0; j < Width; j++)
                {
                    result.Append(data[i, j].ToString("G",CultureInfo.InvariantCulture));

                    if (j < Width - 1)
                    {
                        result.Append('\t');
                    }
                }

                if (i < Height - 1)
                {
                    result.AppendLine();
                }
            }

            return result.ToString();
        }
    }
}