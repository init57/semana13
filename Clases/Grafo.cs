using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Grafo
    {
        // Matriz de adyacencia
        public int[,] ma;

        // Matriz de costos
        public int[,] costo;

        // Lista de ciudades
        public Ciudades lista = null;

        public Grafo(int cantidad)
        {
            ma = new int[cantidad, cantidad];
            costo = new int[cantidad, cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                Console.Write($"Ingrese ciudad {i + 1}: ");
                string ciudad = Console.ReadLine();
                Insertar(ciudad);
            }
        }

        public void Insertar(string elemento)
        {
            Ciudades nuevo = new Ciudades();
            nuevo.ciudades = elemento;

            if (lista == null)
            {
                lista = nuevo;
            }
            else
            {
                Ciudades temp = lista;

                while (temp.sig != null)
                {
                    temp = temp.sig;
                }

                temp.sig = nuevo;
            }
        }

        public void Mostrar()
        {
            Ciudades temp = lista;

            while (temp != null)
            {
                Console.Write(temp.ciudades + " ==> ");
                temp = temp.sig;
            }

            Console.WriteLine("NULL");
        }

        // LLENAR MATRIZ DE ADYACENCIA
        public void LlenarMatriz()
        {
            Ciudades fila = lista;

            for (int i = 0; i < ma.GetLength(0); i++)
            {
                Ciudades columna = lista;

                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    Console.Write($"Existe camino de {fila.ciudades} a {columna.ciudades}? (1=SI, 0=NO): ");
                    ma[i, j] = int.Parse(Console.ReadLine());

                    columna = columna.sig;
                }

                fila = fila.sig;
            }
        }

        // MOSTRAR MATRIZ DE ADYACENCIA
        public void MostrarMatriz()
        {
            Console.WriteLine("\nMATRIZ DE ADYACENCIA");

            for (int i = 0; i < ma.GetLength(0); i++)
            {
                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    Console.Write(ma[i, j] + "\t");
                }

                Console.WriteLine();
            }
        }

        // LLENAR MATRIZ DE COSTOS
        public void LlenarCostos()
        {
            Ciudades fila = lista;

            for (int i = 0; i < costo.GetLength(0); i++)
            {
                Ciudades columna = lista;

                for (int j = 0; j < costo.GetLength(1); j++)
                {
                    if (ma[i, j] == 1)
                    {
                        Console.Write($"Costo de {fila.ciudades} a {columna.ciudades}: ");
                        costo[i, j] = int.Parse(Console.ReadLine());
                    }
                    else
                    {
                        costo[i, j] = 0;
                    }

                    columna = columna.sig;
                }

                fila = fila.sig;
            }
        }

        // MOSTRAR MATRIZ DE COSTOS
        public void MostrarCostos()
        {
            Console.WriteLine("\nMATRIZ DE COSTOS");

            for (int i = 0; i < costo.GetLength(0); i++)
            {
                for (int j = 0; j < costo.GetLength(1); j++)
                {
                    Console.Write(costo[i, j] + "\t");
                }

                Console.WriteLine();
            }
        }

        // CREAR LISTAS DE ADYACENCIA
        public void CrearGrafo()
        {
            Ciudades temp_i = lista;

            for (int i = 0; i < ma.GetLength(0); i++)
            {
                Ciudades temp_j = lista;

                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    if (ma[i, j] == 1)
                    {
                        temp_i.aristas.Add(temp_j);
                    }

                    temp_j = temp_j.sig;
                }

                temp_i = temp_i.sig;
            }
        }

        // RECORRER EL GRAFO
        public void Recorrer(Ciudades actual)
        {
            Console.Clear();

            Console.WriteLine(":::::::::::: RECORRIDO ::::::::::::");
            Console.WriteLine("CIUDAD ACTUAL: " + actual.ciudades);
            Console.WriteLine("===================================");

            for (int i = 0; i < actual.aristas.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {actual.aristas[i].ciudades}");
            }

            Console.WriteLine("0. Salir");
            Console.Write("Ingrese opción: ");

            int op = int.Parse(Console.ReadLine());

            if (op == 0)
                return;

            if (op > 0 && op <= actual.aristas.Count)
            {
                Recorrer(actual.aristas[op - 1]);
            }
        }
    }
}

