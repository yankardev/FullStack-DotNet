string placa = "T5A-924";
string conductor = "Carlos Perez";
string combustible = "Diesel";

int kilometraje = 150000;

decimal galones = 85.50m;
decimal precioGalon = 14.50m;
decimal importeTotal = galones * precioGalon;

DateTime fecha = DateTime.Now;

Console.WriteLine("==================================");
Console.WriteLine("     SISTEMA DE COMBUSTIBLE");
Console.WriteLine("==================================");

Console.WriteLine($"Fecha: {fecha:dd/MM/yyyy HH:mm:ss}");
Console.WriteLine($"Placa: {placa}");
Console.WriteLine($"Conductor: {conductor}");
Console.WriteLine($"Combustible: {combustible}");
Console.WriteLine($"Kilometraje: {kilometraje} km");
Console.WriteLine($"Galones: {galones:F2}");
Console.WriteLine($"Precio por galón: {precioGalon:F2}");
Console.WriteLine($"Importe total: S/ {importeTotal:F2}");

Console.WriteLine("==================================");
