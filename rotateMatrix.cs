using System;

class GfG 
{
    static void rotateMatrix(int[][] mat) 
    {
        int n = mat.Length;
        int[][] res = new int[n][];
        for (int i = 0; i < n; i++) 
        {
            res[i] = new int[n];
        }
        // Rotate the matrix 90 degrees counterclockwise
        for (int i = 0; i < n; i++) 
        {
            for (int j = 0; j < n; j++) 
            {
                res[n - j - 1][i] = mat[i][j];
            }
        }
        // Copy the result matrix back to original matrix
        for (int i = 0; i < n; i++) 
        {
            Array.Copy(res[i], mat[i], n);
        }
    }

    public static void Main() 
    {
        int[][] mat = { 
            new int[] {1, 2, 3, 4}, 
            new int[] {5, 6, 7, 8}, 
            new int[] {9, 10, 11, 12}, 
            new int[] {13, 14, 15, 16} 
        };
        rotateMatrix(mat);
        for (int i = 0; i < mat.Length; i++) 
        {
            for (int j = 0; j < mat[i].Length; j++) 
            {
                Console.Write(mat[i][j] + " ");
            }
            Console.WriteLine();
        }
    }
}
