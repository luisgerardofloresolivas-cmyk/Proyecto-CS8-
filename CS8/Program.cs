using System;
// Sesion 25: introduccion a la recursividad
namespace CS8
{
    class Program
    {
     static void Main(string[]args)
        {
            // Inicializacion
            int producto = 1;
            int i = 4;
            while (i >= 1)
            {
                producto *= i;
                i -= 1;
            }
            Console.Write($"Factorial: {producto}");
            /* Recursividad: Cualidad de recursivo
            Recursivo: [Algo] que se contiene a si mismo un numero indefinifido de veces.
            Funcion recursiva: Funcion unicamente que se continene a si misma.
            Sintaxis funcion recursiva: 
            tipo_dato_devuelto identificador_funcion (parametros)
            {
                caso base
                caso recursivo
            }
             ejemplo 1: Funcion recursiva
            */
            int Factorial(int n) // n = 4
            {
                if (n == 0) // caso base
                {
                    return 1;
                }
                else // caso recursivo
                {
                    return n *= Factorial(n-1);
                }
            }
            Console.WriteLine($"Factorial: {Factorial(5)}");
            /*
            5 * 24 = 120
            4 * 6 = 24
            3 * 2 = 6       casos recursivos
            2 * 1 = 2
            1 * 1 = 1
            
            1               caso base
            */
            // Sesion 26: Funciones recursivas
            int m = 8;
            // Definición
            int FunciónR(int m, int i)
            {
                // Bloque de instrucciones
                if (i == 1) // Caso base
                {
                    return 1;
                }
                else // Caso recursivo
                {
                    if (m % i == 0)
                    {
                        return 1 + FunciónR(m, i - 1);
                    }
                    else
                    {
                        return 0 + FunciónR(m, i - 1);
                    }
                }
            }
            // Invocación e impresión
            Console.WriteLine($"Devolución: {FunciónR(m, m)}");

            // Sesion 27: 
            int a = 8, b = 9;
            int FuncionS(int a, int b)
            {
                if (a == 0 && b ==0)
                {
                    return 0;
                }
                else
                {
                    if (a > 0)
                    {
                        return a + FuncionS(a - 1, b);
                    }
                    else
                    {
                        return b + FuncionS(a, b- 1);
                    }
                }
            }
            Console.WriteLine($"Devolucion: {FuncionS(a, b)}");
            /*
            Invocacion          devolucion             evaluacion 
            Funcion(8,9)        1 + FuncionS(7,9)      h
            */
            int NumeroPerfecto(int n, int p)
            {
                if (n - 1 == 1)
                {
                    return n - 1;
                }  
                else
                {
                    if (p % (n - 1 ) == 0)
                    {
                        return (n - 1) + NumeroPerfecto(n - 1, p);
                    }
                    else
                    {
                        return (n -n) + NumeroPerfecto(n-1, p);
                    }
                }
            }
            Console.WriteLine($"NuneroPerfecto: {NumeroPerfecto(28, 28)}");
            /*
            NumeroPerfecto(28, 28)         0 + NumeroPerfecto(27, 28)      0 + 28 = 28
            NumeroPerfecto(27, 28)         0 + NumeroPerfecto(26, 28)      0 + 28 = 28
            NumeroPerfecto(26, 28)         0 + NumeroPerfecto(25, 28)      0 + 28 = 28
            NumeroPerfecto(25, 28)         0 + NumeroPerfecto(24, 28)      0 + 28 = 28
            NumeroPerfecto(24, 28)         0 + NumeroPerfecto(23, 28)      0 + 28 = 28
            NumeroPerfecto(23, 28)         0 + NumeroPerfecto(22, 28)      0 + 28 = 28
            NumeroPerfecto(22, 28)         0 + NumeroPerfecto(21, 28)      0 + 28 = 28
            NumeroPerfecto(21, 28)         0 + NumeroPerfecto(20, 28)      0 + 28 = 28
            NumeroPerfecto(20, 28)         0 + NumeroPerfecto(19, 28)      0 + 28 = 28
            NumeroPerfecto(19, 28)         0 + NumeroPerfecto(18, 28)      0 + 28 = 28
            NumeroPerfecto(18, 28)         0 + NumeroPerfecto(17, 28)      0 + 28 = 28
            NumeroPerfecto(17, 28)         0 + NumeroPerfecto(16, 28)      0 + 28 = 28
            NumeroPerfecto(16, 28)         0 + NumeroPerfecto(15, 28)      0 + 28 = 28
            NumeroPerfecto(15, 28)         14 + NumeroPerfecto(14, 28)     14 + 14 = 28
            NumeroPerfecto(14, 28)         0 + NumeroPerfecto(13, 28)      0 + 14 = 14
            NumeroPerfecto(13, 28)         0 + NumeroPerfecto(12, 28)      0 + 14 = 14 
            NumeroPerfecto(12, 28)         0 + NumeroPerfecto(11, 28)      0 + 14 = 14
            NumeroPerfecto(11, 28)         0 + NumeroPerfecto(10, 28)      0 + 14 = 14
            NumeroPerfecto(10, 28)         0 + NumeroPerfecto(9, 28)       0 + 14 = 14
            NumeroPerfecto(9, 28)          0 + NumeroPerfecto(8, 28)       0 + 14 = 14
            NumeroPerfecto(8, 28)          7 + NumeroPerfecto(7, 28)       7 + 7 = 14
            NumeroPerfecto(7, 28)          0 + NumeroPerfecto(6, 28)       0 + 7 = 7
            NumeroPerfecto(6, 28)          0 + NumeroPerfecto(5, 28)       0 + 7 = 7
            NumeroPerfecto(5, 28)          4 + NumeroPerfecto(4, 28)       4 + 3 = 7
            NumeroPerfecto(4, 28)          0 + NumeroPerfecto(3, 28)       0 + 3 = 3
            NumeroPerfecto(3, 28)          2 + NumeroPerfecto(2, 28)       2 + 1 = 3
            NumeroPerfecto(2, 28)          1                               1
            */
        }   
    }
}
