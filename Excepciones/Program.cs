using System;

Console.WriteLine("Excepciones");
Console.WriteLine("==========");
Console.WriteLine("Calculadora de Promedios");

int canNotas = 0;

do
{
    try
    {
        Console.WriteLine("Cuantas notas quieres ingresar?");
        canNotas = int.Parse(Console.ReadLine());

        //Validamos que sea mayor a cero
        if (canNotas <= 0)
        {
            throw new Exception("El número de notas debe ser mayor a cero.");
        }
        break;

    }
    catch (FormatException)
    {
        
        Console.WriteLine("Debe ser un numero mayor a cero");
        Console.WriteLine();
    }
    catch (Exception ex)
    {
           Console.WriteLine($"Error: {ex.Message}");
            Console.WriteLine();
    }   

}while (true);

double sumaNotas = 0;

for (int i =0; i < canNotas; i++)
{
    double nota = 0;

    while (true)
    {
            try
            {
                Console.Write($"Ingrese la nota{i + 1}: ");
                nota = double.Parse(Console.ReadLine());

                if (nota < 0 || nota > 100)
                {
                    throw new Exception("La nota debe estar entre 0 y 100");
                }
                break;
            }
            catch (FormatException)
            {
                Console.WriteLine("Debe ingresar un número válido");
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
  
    }
    sumaNotas += nota;
}
//Promedio
double promedio = sumaNotas / canNotas;
Console.WriteLine($"El promedio de las notas es: {promedio}");

