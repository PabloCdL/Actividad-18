using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;

int nota1;
int  nota2;
int nota3;
string nombre = "1";
int opcion;
int contadorreprobados = 0;
int promedio = 0;
int contadorpromedios = 0;
int contadoralumnos = 0;
int contador1 = 0;  
int contador2 = 0;




do
{
    Console.WriteLine("1. Resgitrar alumno");
    Console.WriteLine("2. Mostrar promedio");
    Console.WriteLine("3. Cantidad de aprobados y reprobados");
    Console.WriteLine("4. Salir");
    opcion = int.Parse(Console.ReadLine());
    switch(opcion)
    {
        case 1:
            mostrar(nombre, promedio);
            Console.WriteLine($"El nombre del alumno es {nombre}");
            Console.WriteLine($"El promedio de {nombre} es de: {prom(nota1, nota2, nota3)}");
            contadorpromedios = contadorpromedios + prom(nota1, nota2, nota3);
            contadoralumnos++;
            if (prom(nota1, nota2, nota3) >= 61)
            {
                Console.WriteLine("Aprobado");
                contador1++;
            }else
            {
                Console.WriteLine("Reprobado");
                contador2++;
            }
            break;
        case 2:
            Console.WriteLine($"El promedio general es de: {promgeneral(contadorpromedios, contadoralumnos)}");
            break;
        case 3:
            Console.WriteLine($"La cantidad de alumnos aprobados es: {contador1}");
            Console.WriteLine($"La cantidad de alumnos reprobados es: {contador2}");

            break;
        default:
            Console.WriteLine("opcion no valida");
            break;

    }
}while (opcion != 4);

int prom(int nota1, int nota2, int nota3)
{
    return (nota1 + nota2 + nota3) / 3;
}

int promgeneral(int contadorprimedios, int contadoralumnos)
{
    return contadorprimedios / contadoralumnos;
}

void mostrar(string nombre, int promedio)
{
    Console.WriteLine("Ingrese El nombre del alumno");
    nombre = Console.ReadLine();
    Console.WriteLine("Ingrese la nota 1");
    nota1 = int.Parse(Console.ReadLine());
    Console.WriteLine("Ingrese la nota 2");
    nota2 = int.Parse(Console.ReadLine());
    Console.WriteLine("Ingrese la nota 3");
    nota3 = int.Parse(Console.ReadLine());
}
