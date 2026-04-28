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
            {
                return;
            }
            if (Primero.Sig.Sig == null)
            {
                Primero = Primero.Sig;
                return;
            }
            NodoS actual = Primero;
            while (actual.Sig != null && actual.Sig.Sig != null)
            {
                actual = actual.Sig;
            }

            if (actual.Sig != null)
            {
                actual.Sig = actual.Sig.Sig;
            }
        }

        public ListaEnlazadaS MezclaParImpar(ListaEnlazadaS segunda)
        {
            ListaEnlazadaS resultado = new ListaEnlazadaS();
            List<Carro> impares = new List<Carro>();
            NodoS actual = this.Primero;
            int idx = 1;
            while (actual != null)
            {
                if (idx % 2 == 1)
                {
                    impares.Add(new Carro(actual.Dato.marca, actual.Dato.puertas, actual.Dato.ccmotor));
                }
                actual = actual.Sig;
                idx++;
            }
            List<Carro> pares = new List<Carro>();
            if (segunda != null)
            {
                actual = segunda.Primero;
                idx = 1;
                while (actual != null)
                {
                    if (idx % 2 == 0)
                    {
                        pares.Add(new Carro(actual.Dato.marca, actual.Dato.puertas, actual.Dato.ccmotor));
                    }
                    actual = actual.Sig;
                    idx++;
                }
            }
            int i = 0, j = 0;
            while (i < impares.Count || j < pares.Count)
            {
                if (i < impares.Count)
                {
                    NodoS nuevo = new NodoS(impares[i]);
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
                    i++;
                }
                if (j < pares.Count)
                {
                    NodoS nuevo = new NodoS(pares[j]);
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
                    j++;
                }
            }

            return resultado;
        }
    }
}
