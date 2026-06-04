using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESDAT_SE11_PCT
{
    internal class Nodo
    {
        public Nodo(double numero)
        {
            this.numero = numero;
            this.izquierda = null;
            this.derecha = null;
        }

        public double numero {  get; set; }
        public Nodo izquierda { get; set; }
        public Nodo derecha { get; set; }


    }
}
