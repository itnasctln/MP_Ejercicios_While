using System;

namespace CicloWhile
{
    class Program
    {
        static void Main(string[] args)
        {

            /*Comencemos a practicar con ciclos entonces!
            Recordá siempre leer atentamente lo que se pide en la consigna. Las consignas son cada vez más 
            complejas, con lo cual seguramente vayan necesitando más lectura. Es decir, no alcanza con leer 
            la consigna una sola vez para terminar de entender lo que pide. Puede que tengas que 
            leerlas 5, 10, 15 veces o más. No te preocupes, hay que hacerlo! */



//-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------//

            /*1. Hacer un programa para mostrar los números del 1 al 10. 
            No se debe realizar ningún pedido de datos.*/


            Console.WriteLine("EJERCICIO 1");


            int contador = 1;
            while (contador <= 10)
            {
                Console.WriteLine(contador);
                contador++;
            }


//-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------//

            Console.WriteLine("EJERCICIO 2");

            /* 2. Hacer un programa que solicite el ingreso de 10 números y que muestre el mayor de 
            ellos por pantalla. Solo se debe emitir UN valor por pantalla. */

            int numero;
            int mayor = int.MinValue; // utilizamos MinValue para iniciar con el valor mínimo posible para un entero, si colocaramos un valor fijo, podría ser menor que el primer número ingresado. 

            int x = 0;
            while (x < 10)
            {
                Console.Write("Ingrese un número: ");
                numero = int.Parse(Console.ReadLine());

                if (numero > mayor)
                {
                    //si el numero ingresado es mayor que el mayor actual, lo pisamos.
                    mayor = numero;
                }

                //incrementamos el contador para que el ciclo se detenga al llegar a 10.
                x++;
            }
            Console.WriteLine("El número mayor ingresado es: " + mayor);


            /*3. Hacer un programa que solicite 20 edades y luego calcule el promedio de edad de 
            aquellas personas mayores a 18 años.*/

//-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------//

            Console.WriteLine("EJERCICIO 3");


            int cont;
            int edad;
            int contadorEdadesMayores = 0;
            int sumaEdadesMayores = 0;

            cont = 0;
            while (cont < 20)
            {
                Console.Write("Ingrese una edad: ");
                edad = int.Parse(Console.ReadLine());

                if (edad > 18)
                {
                    //sumamos la edad al total de edades mayores a 18
                    sumaEdadesMayores += edad;
                    //incrementamos el contador de edades mayores a 18
                    contadorEdadesMayores++;
                }

                //incrementamos el contador para que el ciclo se detenga al llegar a 20.
                cont++;
            }

            if (contadorEdadesMayores > 0)
            {
                double promedio = (double)sumaEdadesMayores / contadorEdadesMayores;
                Console.WriteLine("El promedio de edad de las personas mayores a 18 años es: " + promedio);
            }


            /*4. Hacer un programa que solicite UN número y luego calcule y emita un cartel aclaratorio 
            si el mismo es primo o no es primo.  Nota: un número es primo cuando es divisible únicamente 
            por 1 y por sí mismo.*/

//-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------//

            Console.WriteLine("EJERCICIO 4");

            int numeroIngresado;
            bool esPrimo = true;

            Console.Write("Ingrese un número: ");
            numeroIngresado = int.Parse(Console.ReadLine());


            /*if (numeroIngresado < 2)
            {
                Console.WriteLine("El número " + numeroIngresado + " no es primo.");
                esPrimo = false; // Los números menores a 2 no son primos
            }
            else
            {
                //iniciamos el ciclo desde 2 hasta la raíz cuadrada del número ingresado
                for (int t = 2; t <= Math.Sqrt(numeroIngresado); t++)
                {
                    if (numeroIngresado % t == 0)
                    {
                        Console.WriteLine("El número " + numeroIngresado + " no es primo.");
                        esPrimo = false; // Si es divisible por algún número distinto de 1 y sí mismo, no es primo
                        break;
                    }
                    else
                    {
                        esPrimo = true; // Si no se encuentra ningún divisor, es primo
                        Console.WriteLine("El número " + numeroIngresado + " es primo.");
                    }

                }

            }*/


            if (numeroIngresado < 2)
            {
                Console.WriteLine("El número " + numeroIngresado + " no es primo.");
            }
            else
            {
                esPrimo = true; // asumimos que es primo

                for (int t = 2; t <= Math.Sqrt(numeroIngresado); t++)
                {
                    if (numeroIngresado % t == 0)
                    {
                        esPrimo = false;
                        break;
                    }
                }

                if (esPrimo)
                    Console.WriteLine("El número " + numeroIngresado + " es primo.");
                else
                    Console.WriteLine("El número " + numeroIngresado + " no es primo.");
            }



            /*5. Hacer un programa que solicite 20 números y luego emitir por pantalla el máximo de los
            números pares y el mínimo de los números impares. */


//-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------//

            Console.WriteLine("EJERCICIO 5");

            int numingresado;
            int maximoPar = int.MinValue; //iniciamos con el valor mínimo posible   
            int minimoImpar = int.MaxValue; //iniciamos con el valor máximo posible
            int contadorNumeros = 0;

            while (contadorNumeros < 20)
            {
                Console.Write("Ingrese un número: ");
                numingresado = int.Parse(Console.ReadLine());

                if (numingresado % 2 == 0) //si el número es par
                {
                    if (numingresado > maximoPar)
                    {
                        maximoPar = numingresado; //actualizamos el máximo par si el número ingresado es mayor
                    }
                }
                else //si el número es impar
                {
                    if (numingresado < minimoImpar)
                    {
                        minimoImpar = numingresado; //actualizamos el mínimo impar si el número ingresado es menor
                    }
                }

                contadorNumeros++;
            }

            if (maximoPar == int.MinValue)
            {
                Console.WriteLine("No se ingresaron números pares.");
            }
            else
            {
                Console.WriteLine("El máximo de los números pares es: " + maximoPar);
            }
            if (minimoImpar == int.MaxValue)
            {
                Console.WriteLine("No se ingresaron números impares.");
            }
            else
            {
                Console.WriteLine("El mínimo de los números impares es: " + minimoImpar);
            }

        }
    }
}
