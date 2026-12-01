
using System;

namespace ConsoleApp5
{
    public partial class MyMatrix
    {
        public static MyMatrix operator +(MyMatrix A, MyMatrix B)
        {
            if (A.Height != B.Height || A.Width != B.Width) throw new ArgumentException("Матриці повинні мати однаковий розмір.");

            double[,] result = new double[A.Height, A.Width];

            for (int i = 0; i < A.Height; i++)
            {
                for (int j = 0; j < A.Width; j++)
                {
                    result[i, j] = A[i, j] + B[i, j];
                }
            }

            return new MyMatrix(result);
        }

        public static MyMatrix operator *(MyMatrix A, MyMatrix B)
        {
            if (A.Width != B.Height) throw new ArgumentException("Кількість стовпчиків першої матриці повинна дорівнювати кількості рядків другої.");

            double[,] result = new double[A.Height, B.Width];

            for (int i = 0; i < A.Height; i++)
            {
                for (int j = 0; j < B.Width; j++)
                {
                    result[i, j] = 0;

                    for (int k = 0; k < A.Width; k++)
                    {
                        result[i, j] += A[i, k] * B[k, j];
                    }
                }
            }

            return new MyMatrix(result);
        }

        private double[,] GetTransponedArray()
        {
            double[,] result = new double[Width, Height];

            for (int i = 0; i < Height; i++)
            {
                for (int j = 0; j < Width; j++)
                {
                    result[j, i] = this[i, j];
                }
            }

            return result;
        }

        public MyMatrix GetTransponedCopy()
        {
            return new MyMatrix(GetTransponedArray());
        }

        public void TransponeMe()
        {
            data = GetTransponedArray();
        }
    }
}
//матриця з 0 і 1 
//написати на вході маєм нормер позиції - точка входа в матрицю і точку виходу(коорди) 
//треба визначити найкоротший путь 