using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace delegados
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            ObjetoDelegado elDelegado = new ObjetoDelegado(MensajeBienvenida.SaludoBienvenida);

            elDelegado("Hola que tal");

            elDelegado = new ObjetoDelegado(MensajeDespedida.SaludoDespedida);

            elDelegado("hasta luego");
            */

            /*
            List<int> listaNumeros = new List<int>();
            listaNumeros.AddRange(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 });

            Predicate<int> elDelegadoPred = new Predicate<int>(DamePares);

            List<int> numPares = listaNumeros.FindAll(elDelegadoPred);

            foreach (int num in numPares)
            {
                Console.WriteLine(num);
            }
            */

            List<Personas> gente = new List<Personas>();

            Personas P1 = new Personas();
            P1.Nombre = "Juan";
            P1.Edad = 18;

            Personas P2 = new Personas();
            P2.Nombre = "Maria";
            P2.Edad = 25;

            Personas P3 = new Personas();
            P3.Nombre = "Ana";
            P3.Edad = 37;

            gente.AddRange(new Personas[] { P1, P2, P3 });

            Predicate<Personas> elPredicado = new Predicate<Personas>(ExisteJuan);

            bool existe = gente.Exists(elPredicado);

            if (existe) Console.WriteLine("Hay personas que se llaman Juan");
            else Console.WriteLine("No hay hay nadie llamado Juan");
        }
        //definición de objeto delegado

        //delegate void ObjetoDelegado(string msj);

        /*
        static bool DamePares(int num)
        {
            if (num % 2 == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        */

        static bool ExisteJuan(Personas persona)
        {
            if (persona.Nombre == "Juan") return true;
            else return false;



        }

    }
}
