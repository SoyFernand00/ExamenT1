using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen
{
    internal class NodoS
    {
        public Carro Dato { get; set; }
        public NodoS Sig { get; set; }
        public NodoS Ant { get; set; }

        public NodoS(Carro dato)
        {
            Dato = dato;
            Sig = null;
            Ant = null;
        }
    }
}
