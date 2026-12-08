using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MathNet.Numerics.LinearAlgebra.Double;

namespace Matrix2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //initialization of matrix
            var matrix = DenseMatrix.OfArray(new double[,]
            {
                {1 ,2,-1},
                {2, 1, 3},
                {3,-1, 2}
            });

            //finding the determinant
            var determinant = matrix.Determinant();
            Console.WriteLine($"Determinant: {determinant}");
          
            //initialization of a vector of the solution
            var vector = new DenseVector(new[] { -3.0, 12.0, 13.0 });

            //solving a system of linear equations
            var solution = matrix.Solve(vector);
            Console.WriteLine("Solution: " + string.Join(", ", solution.ToArray()));

            //multiplying the matrix by coeficient 5
            matrix = matrix * 5;
            Console.WriteLine("Scaled matrix: ");
            for (int i = 0; i < matrix.RowCount; i++)
            {
                for (int j = 0; j < matrix.ColumnCount; j++)
                {
                    Console.Write(matrix[i, j] + " ");
                }
                Console.WriteLine();
            }
            var matrix2 = DenseMatrix.OfArray(new double[,]
            {
                {1 ,2,-1},
                {2, 1, 3},
                {3,-1, 2}
            });
            var matrix3 = matrix2 + matrix;
            Console.WriteLine("Matrix Addition Result: ");
            for (int i = 0; i < matrix.RowCount; i++)
            {
                for (int j = 0; j < matrix.ColumnCount; j++)
                {
                    Console.Write(matrix[i, j] + " ");
                }
                Console.WriteLine();
            }

        }
    }
}
