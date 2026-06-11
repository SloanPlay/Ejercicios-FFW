using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("===== EJERCICIOS DE CICLOS Y ARREGLOS =====");
        Console.WriteLine("1. Contador simple");
        Console.WriteLine("2. Suma de números");
        Console.WriteLine("3. Tabla de multiplicar");
        Console.WriteLine("4. Números pares");
        Console.WriteLine("5. Promedio de notas");
        Console.WriteLine("6. Arreglo de números");
        Console.WriteLine("7. Mayor y menor en un arreglo");
        Console.WriteLine("8. Positivos, negativos y ceros");
        Console.WriteLine("9. Búsqueda en un arreglo");
        Console.WriteLine("10. Frecuencia de valores");

        Console.Write("\nSeleccione un ejercicio: ");
        int opcion = int.Parse(Console.ReadLine());

        switch (opcion)
        {
            case 1:
                for (int i = 1; i <= 10; i++)
                {
                    Console.WriteLine(i);
                }
                break;

            case 2:
                int suma = 0;
                int contador = 1;

                while (contador <= 100)
                {
                    suma += contador;
                    contador++;
                }

                Console.WriteLine($"La suma es: {suma}");
                break;

            case 3:
                Console.Write("Ingrese un número: ");
                int numero = int.Parse(Console.ReadLine());

                for (int i = 1; i <= 10; i++)
                {
                    Console.WriteLine($"{numero} x {i} = {numero * i}");
                }
                break;

            case 4:
                for (int i = 2; i <= 50; i += 2)
                {
                    Console.WriteLine(i);
                }
                break;

            case 5:
                Console.Write("Cantidad de notas: ");
                int cantidadNotas = int.Parse(Console.ReadLine());

                double sumaNotas = 0;

                for (int i = 1; i <= cantidadNotas; i++)
                {
                    Console.Write($"Nota {i}: ");
                    double nota = double.Parse(Console.ReadLine());
                    sumaNotas += nota;
                }

                Console.WriteLine($"Promedio: {sumaNotas / cantidadNotas:F2}");
                break;

            case 6:
                int[] numeros6 = new int[5];

                for (int i = 0; i < numeros6.Length; i++)
                {
                    Console.Write($"Número {i + 1}: ");
                    numeros6[i] = int.Parse(Console.ReadLine());
                }

                Console.WriteLine("\nValores ingresados:");

                for (int i = 0; i < numeros6.Length; i++)
                {
                    Console.WriteLine(numeros6[i]);
                }
                break;

            case 7:
                int[] numeros7 = new int[10];

                for (int i = 0; i < numeros7.Length; i++)
                {
                    Console.Write($"Número {i + 1}: ");
                    numeros7[i] = int.Parse(Console.ReadLine());
                }

                int mayor = numeros7[0];
                int menor = numeros7[0];

                for (int i = 1; i < numeros7.Length; i++)
                {
                    if (numeros7[i] > mayor)
                        mayor = numeros7[i];

                    if (numeros7[i] < menor)
                        menor = numeros7[i];
                }

                Console.WriteLine($"Mayor: {mayor}");
                Console.WriteLine($"Menor: {menor}");
                break;

            case 8:
                Console.Write("Cantidad de números: ");
                int n = int.Parse(Console.ReadLine());

                int[] numeros8 = new int[n];

                for (int i = 0; i < n; i++)
                {
                    Console.Write($"Número {i + 1}: ");
                    numeros8[i] = int.Parse(Console.ReadLine());
                }

                int positivos = 0;
                int negativos = 0;
                int ceros = 0;

                for (int i = 0; i < n; i++)
                {
                    if (numeros8[i] > 0)
                        positivos++;
                    else if (numeros8[i] < 0)
                        negativos++;
                    else
                        ceros++;
                }

                Console.WriteLine($"Positivos: {positivos}");
                Console.WriteLine($"Negativos: {negativos}");
                Console.WriteLine($"Ceros: {ceros}");
                break;

            case 9:
                int[] numeros9 = { 10, 20, 30, 40, 50 };

                Console.Write("Número a buscar: ");
                int buscar = int.Parse(Console.ReadLine());

                bool encontrado = false;

                for (int i = 0; i < numeros9.Length; i++)
                {
                    if (numeros9[i] == buscar)
                    {
                        Console.WriteLine($"Encontrado en la posición {i}");
                        encontrado = true;
                        break;
                    }
                }

                if (!encontrado)
                {
                    Console.WriteLine("Número no encontrado.");
                }

                break;

            case 10:
                Console.Write("Cantidad de números: ");
                int cantidad = int.Parse(Console.ReadLine());

                int[] numeros10 = new int[cantidad];

                for (int i = 0; i < cantidad; i++)
                {
                    Console.Write($"Número {i + 1}: ");
                    numeros10[i] = int.Parse(Console.ReadLine());
                }

                Console.WriteLine("\nFrecuencia:");

                for (int i = 0; i < cantidad; i++)
                {
                    bool yaContado = false;

                    for (int j = 0; j < i; j++)
                    {
                        if (numeros10[i] == numeros10[j])
                        {
                            yaContado = true;
                            break;
                        }
                    }

                    if (!yaContado)
                    {
                        int frecuencia = 0;

                        for (int j = 0; j < cantidad; j++)
                        {
                            if (numeros10[i] == numeros10[j])
                            {
                                frecuencia++;
                            }
                        }

                        Console.WriteLine($"Número {numeros10[i]}: {frecuencia} veces");
                    }
                }

                break;

            default:
                Console.WriteLine("Opción inválida.");
                break;
        }

        Console.WriteLine("\nPresione una tecla para salir...");
        Console.ReadKey();
    }
}