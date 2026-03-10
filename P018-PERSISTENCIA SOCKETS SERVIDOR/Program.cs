using System;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

class ClienteTCP
{
    static void Main()
    {
        Console.Write("Introduce la IP del servidor: ");
        string servidor = Console.ReadLine();

        Console.Write("Introduce el puerto del servidor: ");
        int puerto = int.Parse(Console.ReadLine());

        try
        {
            TcpClient cliente = new TcpClient(servidor, puerto);
            NetworkStream stream = cliente.GetStream();

            Console.Write("Nombre del estudiante: ");
            string nombre = Console.ReadLine();

            Console.Write("Edad del estudiante: ");
            int edad = int.Parse(Console.ReadLine());

            Console.Write("Carrera del estudiante: ");
            string carrera = Console.ReadLine();

            var estudiante = new
            {
                Nombre = nombre,
                Edad = edad,
                Carrera = carrera
            };

            string json = JsonSerializer.Serialize(estudiante);
            byte[] datos = Encoding.UTF8.GetBytes(json);

            stream.Write(datos, 0, datos.Length);
            Console.WriteLine("Datos enviados al servidor.");

            cliente.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al conectar con el servidor: " + ex.Message);
        }
    }
}
