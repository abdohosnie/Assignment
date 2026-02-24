using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Client
{
    static void Main(string[] args)
    {
        Console.WriteLine("Abdelraman Hosnie");
        Console.WriteLine("CSYS");
        Console.WriteLine("1");

        IPEndPoint serverEndPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8000);
        Socket clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        clientSocket.Connect(serverEndPoint);

        Console.WriteLine("Connected to the server.");

        // Receive everything in one go (file name length + file name + file content)
        byte[] data = new byte[1024 * 1024]; // 1 MB buffer
        int bytesRead = clientSocket.Receive(data);

        // First 4 bytes indicate the length of the file name
        int fileNameLength = BitConverter.ToInt32(data, 0);

        // Read the file name
        string fileName = Encoding.UTF8.GetString(data, 4, fileNameLength);

        // Read the file content
        int fileDataStartIndex = 4 + fileNameLength;
        int fileContentLength = bytesRead - fileDataStartIndex;

        byte[] fileContentBytes = new byte[fileContentLength];
        Array.Copy(data, fileDataStartIndex, fileContentBytes, 0, fileContentLength);

        File.WriteAllBytes(fileName, fileContentBytes);

        Console.WriteLine("File received and saved as: " + fileName);
        
        clientSocket.Shutdown(SocketShutdown.Both);
        clientSocket.Close();
    }
}