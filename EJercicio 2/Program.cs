int opcion;
string producto = "";
int cantproductos = 0;
double preciounitario = 0;
double totalventa = 0;
double contadoratotales = 0;
double auxcantidades = 0;
double ventamayor = 0;
int cantidadventas = 0;
do
{
    Console.WriteLine("Control de ventas");
    Menu();
    opcion = int.Parse(Console.ReadLine());
    switch (opcion)
    {
        case 1:
            datos();
            totalventa = total(cantproductos, preciounitario);
            if (totalventa > ventamayor)
            {
                ventamayor = totalventa;
            }
            cantidadventas++;
            resumen();

            break;
        case 2:
            Console.WriteLine($"El total vendido del producto: {producto} es : Q{totalventa}");
            break;
        case 3:
            Console.WriteLine($"El promedio de ventas es de: {contadoratotales/cantidadventas} %");
            break;
        case 4:
            Console.WriteLine($"La venta mayor registrada es: Q{ventamayor}");
           
            break;
        default:
            Console.WriteLine("Opcion no valida");
            break;
    }

} while (opcion != 5);

void Menu()
{
    Console.WriteLine("1. registrar venta");
    Console.WriteLine("2. Total vendido");
    Console.WriteLine("3. Promedio de ventas");
    Console.WriteLine("4. Venta mayor regisrada");
    Console.WriteLine("5. Salir");
}

double total(int cantproductos,  double preciounitario)
{   
    totalventa = cantproductos * preciounitario;
    auxcantidades = auxcantidades + cantproductos;
    contadoratotales = contadoratotales + totalventa;
    return totalventa;
}

void datos()
{
    Console.WriteLine("Ingrese el nombre del producto");
    producto = Console.ReadLine();
    Console.WriteLine("Ingrese la cantidad vendida");
    cantproductos = int.Parse(Console.ReadLine());
    Console.WriteLine("Ingrese el precio por unidad del producto");
    preciounitario = int.Parse(Console.ReadLine());
}

void resumen()
{
    Console.WriteLine($"RESUMIDITO");
    Console.WriteLine($"Producto: {producto}");
    Console.WriteLine($"Cantidad: {cantproductos}");
    Console.WriteLine($"Precio Unitario: {preciounitario}");
    Console.WriteLine($"Total de venta: Q{totalventa}");
}