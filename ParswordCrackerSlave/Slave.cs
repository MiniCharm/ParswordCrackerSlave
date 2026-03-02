// See https://aka.ms/new-console-template for more information
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;

public class Slave
{
    public void connect(string host, int port)
    {
        TcpClient client = new TcpClient(host,port);
        Console.WriteLine("Connected to server");
        Stream stream = client.GetStream();
        StreamReader Sreader = new StreamReader(stream);
        StreamWriter Swriter = new StreamWriter(stream);

        Swriter.AutoFlush = true;

        Swriter.WriteLine("Paswords");
    }
}
