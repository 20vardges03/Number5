using System;

class Program
{
    static int SumNeighbors(int[,] m, int x, int y)
    {
        int n = m.GetLength(0);
        int k = m.GetLength(1);
        int sum = 0;

        int[] dx = { -1, -1, -1, 0, 0, 1, 1, 1 };
        int[] dy = { -1, 0, 1, -1, 1, -1, 0, 1 };

        for (int t = 0; t < 8; t++)
        {
            int nx = x + dx[t];
            int ny = y + dy[t];

            if (nx >= 0 && nx < n && ny >= 0 && ny < k)
                sum += m[nx, ny];
        }

        return sum;
    }

    static void Main()
    {
        Console.Write("n = ");
        int n = int.Parse(Console.ReadLine());

        Console.Write("m = ");
        int m = int.Parse(Console.ReadLine());

        int[,] arr = new int[n, m];
        Random rnd = new Random();

        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
                arr[i, j] = rnd.Next(1, 10);

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
                Console.Write(arr[i, j] + " ");
            Console.WriteLine();
        }

        Console.Write("i = ");
        int I = int.Parse(Console.ReadLine());

        Console.Write("j = ");
        int J = int.Parse(Console.ReadLine());

        int result = SumNeighbors(arr, I, J);

        Console.WriteLine("Հարևանների գումարը = " + result);
    }
}
