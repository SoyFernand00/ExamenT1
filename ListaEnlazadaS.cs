using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen
{
    internal class ListaEnlazadaS
    {
        public NodoS Primero { get; set; }
        public NodoS Ultimo { get; set; }

        public void AgregaDosCarros(string marca1, int puerta1, double ccmotor1, string marca2, int puerta2, double ccmotor2)
        {
            Carro carro1 = new Carro(marca1, puerta1, ccmotor1);
            Carro carro2 = new Carro(marca2, puerta2, ccmotor2);
            NodoS nodo1 = new NodoS(carro1);
            NodoS nodo2 = new NodoS(carro2);
            if (Primero == null)
            {
                Primero = nodo1;
                Ultimo = nodo1;
            }
            else
            {
                Ultimo.Sig = nodo1;
                Ultimo = nodo1;
            }
            Ultimo.Sig = nodo2;
            Ultimo = nodo2;
        }
        public String toString()
        {
            String resultado1 = "";
            String resultado2 = "";
            NodoS actual = Primero;
            while (actual != null)
            {
                resultado1 += actual.Dato.marca + "\n";
                resultado2 += actual.Dato.ccmotor + "\n";
                actual = actual.Sig;
            }
            return "\tMarcas\n" + resultado1 + "\tCCMOTOR\n" + resultado2;
        }
        public ListaEnlazadaS ListaSegunPuerta(int min, int max)
        {
            ListaEnlazadaS resultado = new ListaEnlazadaS();
            NodoS actual = Primero;
            while (actual != null)
            {
                int puertas = actual.Dato.puertas;
                if (puertas >= min && puertas <= max)
                {
                    Carro copia = new Carro(actual.Dato.marca, actual.Dato.puertas, actual.Dato.ccmotor);
                    NodoS nuevo = new NodoS(copia);
                    if (resultado.Primero == null)
                    {
                        resultado.Primero = nuevo;
                        resultado.Ultimo = nuevo;
                    }
                    else
                    {
                        resultado.Ultimo.Sig = nuevo;
                        resultado.Ultimo = nuevo;
                    }
                }
                actual = actual.Sig;
            }
            return resultado;
        }
        public void QuitaPenultimoCarro()
        {
            if (Primero == null || Primero.Sig == null)
                return;

            if (Primero.Sig.Sig == null)
            {
                Primero = Primero.Sig;
                return;
            }

            NodoS actual = Primero;

            while (actual.Sig.Sig.Sig != null)
            {
                actual = actual.Sig;
            }

            actual.Sig = actual.Sig.Sig;
        }
        public ListaEnlazadaS MezclaParImpar(ListaEnlazadaS segunda)
        {
            ListaEnlazadaS resultado = new ListaEnlazadaS();

            NodoS p = this.Primero;
            NodoS q = segunda.Primero;

            int pos1 = 1;
            int pos2 = 1;

            while (p != null || q != null)
            {
                while (p != null && pos1 % 2 == 0)
                {
                    p = p.Sig;
                    pos1++;
                }

                if (p != null)
                {

                    Carro copia = new Carro(p.Dato.marca, p.Dato.puertas, p.Dato.ccmotor);
                    NodoS nuevo = new NodoS(copia);

                    if (resultado.Primero == null)
                    {
                        resultado.Primero = nuevo;
                        resultado.Ultimo = nuevo;
                    }
                    else
                    {
                        resultado.Ultimo.Sig = nuevo;
                        resultado.Ultimo = nuevo;
                    }

                    p = p.Sig;
                    pos1++;
                }
                while (q != null && pos2 % 2 != 0)
                {
                    q = q.Sig;
                    pos2++;
                }

                if (q != null)
                {
                    Carro copia = new Carro(q.Dato.marca, q.Dato.puertas, q.Dato.ccmotor);
                    NodoS nuevo = new NodoS(copia);

                    if (resultado.Primero == null)
                    {
                        resultado.Primero = nuevo;
                        resultado.Ultimo = nuevo;
                    }
                    else
                    {
                        resultado.Ultimo.Sig = nuevo;
                        resultado.Ultimo = nuevo;
                    }

                    q = q.Sig;
                    pos2++;
                }
            }

            return resultado;
        }
    }
}
