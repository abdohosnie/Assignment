using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Server
{
    static void Main(string[] args)
    {
        Console.WriteLine("Abdelraman Hosnie");
        Console.WriteLine("CSYS");
        Console.WriteLine("1");

        if (args.Length == 0)
        {
            Console.WriteLine("Please provide the file name as an argument.");
            return;
        }

        string filePath = args[0];

        if(!File.Exists(filePath))
        {
            Console.WriteLine($"File '{filePath}' does not exist.");
            return;
        }

        IPEndPoint localEndPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8000);
        Socket serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        serverSocket.Bind(localEndPoint);
        serverSocket.Listen(5);

        Console.WriteLine("Server is listening on 127.0.0.1:8000...");
        Socket clientSocket = serverSocket.Accept();
        Console.WriteLine("Client connected.");

        string fileName = Path.GetFileName(filePath);
        byte[] fileNameBytes = Encoding.UTF8.GetBytes(fileName);
        byte[] fileContentBytes = File.ReadAllBytes(filePath);

        // The first 4 bytes will indicate the length of the file name, followed by the file name and then the file content
        byte[] fileNameLengthBytes = BitConverter.GetBytes(fileNameBytes.Length);

        // Create final byte array to send
        byte[] dataToSend = new byte[4 + fileNameBytes.Length + fileContentBytes.Length];

        // Copy data
        fileNameLengthBytes.CopyTo(dataToSend, 0);
        fileNameBytes.CopyTo(dataToSend, 4);
        fileContentBytes.CopyTo(dataToSend, 4 + fileNameBytes.Length);

        // Send the data to the client
        clientSocket.Send(dataToSend);

        Console.WriteLine($"Sent file '{fileName}' to the client.");

        clientSocket.Shutdown(SocketShutdown.Both);
        Console.WriteLine("Client connection closed.");
        clientSocket.Close();
        serverSocket.Close();
    }
}