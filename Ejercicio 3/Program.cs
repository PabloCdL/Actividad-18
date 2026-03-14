using System.Threading.Channels;

int opcion;
double radio;
double bas;
double altura;
double numero;
double aux = 1;
string res;
do
{
    menu();
    opcion = int.Parse(Console.ReadLine());
    switch(opcion)
    {
        case 1:
            Console.WriteLine("Ingrese el radio del circulo: ");
            radio = double.Parse(Console.ReadLine());
            mostrar($"El area del circulo es: {circulo(radio)}");
            break;
        case 2:
            Console.WriteLine("Ingrese la base del triangulo: ");
            bas = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese la altura del triangulo: ");
            altura = double.Parse(Console.ReadLine());
            mostrar($"El area del triangulo es: {triangulo(bas, altura)}");
            break;
        case 3:
            Console.WriteLine("Ingrese un numero para encontar su factorial: ");
            numero = double.Parse(Console.ReadLine());
            mostrar($"El factorial de {numero} es: {factorial(numero)}");
            break;
        case 4:
            Console.WriteLine("Ingrese un numero: ");
            numero = double.Parse(Console.ReadLine());
            mostrar($"El numero {numero} es: {par(numero)}");
            break;
        default:
            break;
    }
}while (opcion != 5);
Console.WriteLine("Saliendo...");

void menu()
{
    Console.WriteLine("1. Area de un circulo");
    Console.WriteLine("2. Area de un triangulo");
    Console.WriteLine("3. Factorial de un numero");
    Console.WriteLine("4. Numero par o impar");
    Console.WriteLine("5. Salir");
}

double circulo(double radio)
{
    return double.Pi * Math.Pow(radio, 2);
}

double triangulo(double bas, double altura)
{
    return (bas * altura) / 2;
}

double factorial(double numero)
{
    aux = 1;
    for (int i = 1; i <= numero; i++)
    {
        
        aux = aux * i;
    }
    return aux;
}

string par(double numero)
{
    if (numero % 2 == 0)
    {
        res = "Par"; 
        return res;
    }
    else
    {
        res = "Impar";
        return res;
    }
}

void mostrar(string mensaje)
{
    Console.WriteLine(mensaje);
}
