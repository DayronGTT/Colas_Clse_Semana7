using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Reflection.Emit;
using System.Text;

namespace Colasmain
{
    public class Cola
    {
        Nodos principio = null;
        Nodos ultimo = null;
        public void Encolar(string dt)
        {
            Nodos nuevo = new Nodos();
            nuevo.dato = dt;
            nuevo.siguiente = null;
            if (principio == null)
            {
                principio = nuevo;
                ultimo = nuevo;
            }
            else
            {
                ultimo.siguiente = nuevo;
                ultimo = nuevo;
            }
        }
        public void Mostrar()
        {
            Nodos temp = principio;
            while (temp != null)
            {
                Console.WriteLine(temp.dato);
                temp = temp.siguiente;
            }
        }
        public void Desencolar()
        {
            if (principio == null)
            {
                Console.WriteLine("no hay nada que eliminar");
                return;
            }
            if (principio != null)
            {
                Nodos temp = principio;
                principio = principio.siguiente;
                Console.WriteLine("desencolado");
            }
        }
        public string Pekk()
        {
            return principio.dato;
        }
    }
}
