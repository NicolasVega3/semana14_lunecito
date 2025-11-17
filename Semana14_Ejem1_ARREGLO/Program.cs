using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana14_Ejem1_ARREGLO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Creamos un arreglo bidimencional
            string[,] arregloBidimencional = new string[3, 2];

            string[,] arregloCurso = { { "FUNAL", "FUNDAMENTOS DE ALGORITMOS", "5", "6" }, { "MATBA", "MATEMATICA BASIC", "3", "4" }, { "COMUN", "COMUNICACÍON 1", "3", "5" } };//aqui estan las 3 columnas esto seria un arreglo listo para ingresarlo al ARREGLO BIMENSIONAL

            string[,] arregloProducto = new string[100, 5];

            //Mostran los datos de un arreglo arregloCurso
            Console.WriteLine(arregloCurso[0, 0]);
            Console.WriteLine(arregloCurso[0, 1]);
            Console.WriteLine(arregloCurso[0, 2]);
            Console.WriteLine(arregloCurso[0, 3]);

            //Mostrar los datos usando estructuras repetitivas

            Console.WriteLine("Tamaño de la filas: " + arregloCurso.GetLength(0));
            Console.WriteLine("Tamaño de la columnas: " + arregloCurso.GetLength(1));


            //Este for nos permite leer las filas del arreglo con la funcion GETLENGTH(0)
            for (int i = 0; i < arregloCurso.GetLength(0); i++) 
            {
                //Este segundo for nos permite leer las columnas del arreglo con la funcion GETLENGTH(1)
                for (int j = 0; j < arregloCurso.GetLength(1); j++) 
                {
                    Console.Write(" | " + arregloCurso[i, j] + " | ");
                }

                //Al terminar de leer todas las columnas, se hace un salto de linea
                Console.WriteLine();

            }

           

        }
    }
}
