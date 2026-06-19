using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace SEMANA13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Grafo g = new Grafo(3);

            g.Mostrar();

            g.LlenarMatriz();
            g.MostrarMatriz();

            g.LlenarCostos();
            g.MostrarCostos();

            g.CrearGrafo();

            g.Recorrer(g.lista);

           

        }
    }
}
