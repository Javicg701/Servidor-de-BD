using System;
using System.Net.Sockets;
using System.Text;
using Newtonsoft.Json;

class Usuario
{
    public string nombre { get; set; }
    public int edad { get; set; }
    public string correo { get; set; }
}

class Cliente
{
    static void Main()
    {
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();

        Console.Write("Edad: ");
        int edad = int.Parse(Console.ReadLine());

        Console.Write("Correo: ");
        string correo = Console.ReadLine();

        Usuario usuario = new Usuario
        {
            nombre = nombre,
            edad = edad,
            correo = correo
        };

        string json = JsonConvert.SerializeObject(usuario);

        TcpClient cliente = new TcpClient("172.16.10.27", 5000);
        NetworkStream stream = cliente.GetStream();

        byte[] data = Encoding.UTF8.GetBytes(json);

        stream.Write(data, 0, data.Length);

        byte[] buffer = new byte[1024];
        int bytes = stream.Read(buffer, 0, buffer.Length);

        string respuesta = Encoding.UTF8.GetString(buffer, 0, bytes);

        Console.WriteLine("Respuesta del servidor: " + respuesta);

        cliente.Close();
    }
}