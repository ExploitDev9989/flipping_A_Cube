namespace flipping_A_Cube
{
    internal class Program
    {
        static void Main(string[] args)

        {
            int[][] matrix =
            {
            new int[] { 1, 2, 3 },
            new int[] { 4, 5, 6 },
            new int[] { 7, 8, 9 }
        };

            RotateMatrix(matrix);
            PrintMatrix(matrix);
        }

        static void RotateMatrix(int[][] matrix)
        {
            int n = matrix.Length;

            // STEP 1: Transpose the matrix
            // Swap rows with columns
            for (int row = 0; row < n; row++)
            {
                for (int col = row + 1; col < n; col++)
                {
                    int temp = matrix[row][col];
                    matrix[row][col] = matrix[col][row];
                    matrix[col][row] = temp;
                }
            }

            // STEP 2: Reverse each row
            for (int row = 0; row < n; row++)
            {
                int left = 0;
                int right = n - 1;

                while (left < right)
                {
                    int temp = matrix[row][left];
                    matrix[row][left] = matrix[row][right];
                    matrix[row][right] = temp;

                    left++;
                    right--;
                }
            }
        }

        static void PrintMatrix(int[][] matrix)
        {
            for (int i = 0; i < matrix.Length; i++)
            {
                for (int j = 0; j < matrix[i].Length; j++)
                {
                    Console.Write(matrix[i][j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}