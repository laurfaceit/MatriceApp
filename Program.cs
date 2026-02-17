namespace ConsoleApp17
{
    internal class Program
    {
        static void AfisareMatrice(int[,] matrice,int n,int m)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    Console.Write(matrice[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
        static void AfisareMaxPeLinii(int[,] matrice, int n, int m)
        {
            for (int i = 0; i < n; i++)
            {
                int max = matrice[i, 0];
                for (int j = 1; j < m; j++)
                {
                    if (matrice[i, j] > max)
                        max = matrice[i, j];
                }
                Console.WriteLine($"Linia {i}: {max}");
            }
        }
        static void AfisareSumaPeColoane(int[,] matrice, int n, int m)
        {
            for (int j = 0; j < m; j++)
            {
                int sum = 0;
                for (int i = 0; i < n; i++)
                {
                    sum += matrice[i, j];
                }
                Console.WriteLine(sum);
            }
        }
        static void AfisareProdusPeColoane(int[,] matrice, int n, int m)
        {
            for (int j = 0; j < m; j++)
            {
                int prod = 1;
                for (int i = 0; i < n; i++)
                {
                    prod *= matrice[i, j];
                }
                Console.WriteLine(prod);
            }
        }
        static void VerificaSimetrie(int[,] matrice, int n, int m)
        {
            if (n != m)
            {
                Console.WriteLine("Matricea NU este simetrica (nu este patratica).");
                return;
            }

            bool simetrica = true;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (matrice[i, j] != matrice[j, i])
                    {
                        simetrica = false;
                        break;
                    }
                }
            }

            if (simetrica)
                Console.WriteLine("Matricea este simetrica.");
            else
                Console.WriteLine("Matricea NU este simetrica.");
        }

        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            int m = int.Parse(Console.ReadLine());
            int[,] matrice = new int[n, m];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    matrice[i, j] = int.Parse(Console.ReadLine());
                }
            }
            Console.WriteLine("Matricea introdusa:");
            AfisareMatrice(matrice, n, m);
            Console.WriteLine("Suma pe fiecare coloana:");
            AfisareSumaPeColoane(matrice, n, m);
            Console.WriteLine("Produs pe fiecare coloana:");
            AfisareProdusPeColoane(matrice, n, m);
            Console.WriteLine();
            VerificaSimetrie(matrice, n, m);
        }
    }
}
