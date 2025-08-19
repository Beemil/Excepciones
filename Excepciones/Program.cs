using System;

Console.WriteLine("Excepciones");
Console.WriteLine("==========");
Console.WriteLine("Calculadora de Promedios");

int canNotas = 0;

do
{ 
    Console.WriteLine("Cuantas notas quieres ingresar?");
    canNotas = int.Parse(Console.ReadLine()!);
}