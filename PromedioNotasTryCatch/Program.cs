using System;

namespace PromedioNotasTryCatch
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int cantidadNotas = 0;

                do
                {
                    try
                    {
                        Console.Write("Ingrese la cantidad de notas a promediar: ");
                        string entrada = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(entrada))
                            throw new Exception("Entrada vacía. Por favor ingrese un número entero mayor que cero.");

                        cantidadNotas = int.Parse(entrada);

                        if (cantidadNotas <= 0)
                            throw new Exception("El número de notas debe ser mayor que cero.");
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Formato inválido: por favor escriba un número entero");
                    }
                    catch (OverflowException)
                    {
                        Console.WriteLine("Número demasiado grande. Intente con un valor más pequeño.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }

                } while (cantidadNotas <= 0);

                double suma = 0.0;
                for (int i = 1; i <= cantidadNotas; i++)
                {
                    bool notaValida = false;
                    while (!notaValida)
                    {
                        try
                        {
                            Console.Write("Ingrese la nota: ");
                            string entradaNota = Console.ReadLine();

                            if (string.IsNullOrWhiteSpace(entradaNota))
                                throw new Exception("Entrada vacía. Ingrese un número entre 0 y 100.");

                            double nota = double.Parse(entradaNota);

                            if (nota < 0 || nota > 100)
                                throw new Exception("La nota debe estar entre 0 y 100.");

                            suma += nota;
                            notaValida = true;
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Formato inválido: por favor ingrese un número válido.");
                        }
                        catch (OverflowException)
                        {
                            Console.WriteLine("Número demasiado grande o pequeño.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error: {ex.Message}");
                        }
                    }
                }

                double promedio = suma / cantidadNotas;
                Console.WriteLine();
                Console.WriteLine("Resultado ");
                Console.WriteLine($"Cantidad de notas: {cantidadNotas}");
                Console.WriteLine($"Suma total: {suma:F2}");
                Console.WriteLine($"Promedio: {promedio:F2}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ocurrió un error inesperado:");
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine();
                Console.WriteLine("Presione cualquier tecla para salir...");
                Console.ReadKey();
            }
        }
    }
}
