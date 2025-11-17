/*
 Modelo de como se debe trabajar su projecto final
    SISTEMAS DE VENTAS
===============================
    *BIBLIOTECAS
    *CLASES
    *ARREGLO UNIDIMENSIONALES Y BIDIMENSIONALES
    *ESTRUCTURAS REPETITIVAS
    *ESTRUCTURRAS CONDICIONALES
    *OPERADORES ARITMETICOS; LOGICOS Y RELACIONALES
*/

using System;
using BIBLIOTECA_VENTAS;

namespace SYS_VENTAS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ClaseInterfaz.Interfaz();
            ClaseInterfaz.MenuDinamico();
            Console.ReadKey();
        }
    }
}
