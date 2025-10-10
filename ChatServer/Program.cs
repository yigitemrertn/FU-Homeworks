using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class Program
{
    static TcpListener listener;
    static List<StreamWriter> clients = new List<StreamWriter>();
    static object clientsLock = new object();
    const int PORT = 5000;

    static void Main()
    {
        listener = new TcpListener(IPAddress.Any, PORT);
        listener.Start();
        Console.WriteLine($"Server çalışıyor - port {PORT}");

        try
        {
            while (true)
            {
                TcpClient tcp = listener.AcceptTcpClient();
                Console.WriteLine("Yeni client bağlandı: " + tcp.Client.RemoteEndPoint);
                Thread t = new Thread(() => HandleClient(tcp));
                t.IsBackground = true;
                t.Start();
            }
        }
        finally
        {
            listener.Stop();
        }
    }

    static void HandleClient(TcpClient tcp)
    {
        StreamReader reader = null;
        StreamWriter writer = null;

        try
        {
            var stream = tcp.GetStream();
            reader = new StreamReader(stream, Encoding.UTF8);
            writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

            lock (clientsLock)
            {
                clients.Add(writer);
            }

            string line;
            while ((line = reader.ReadLine()) != null)
            {
                Console.WriteLine(line);
                Broadcast(line, writer);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Client hata: " + ex.Message);
        }
        finally
        {
            if (writer != null)
            {
                lock (clientsLock)
                {
                    clients.Remove(writer);
                }
            }
            tcp.Close();
            Console.WriteLine("Client bağlantısı kapandı.");
        }
    }

    static void Broadcast(string message, StreamWriter exclude)
    {
        lock (clientsLock)
        {
            foreach (var w in clients.ToArray())
            {
                try
                {
                    if (w != exclude)
                        w.WriteLine(message);
                }
                catch
                {
                    // problems? ignore (client zaten kopmuş olabilir)
                }
            }
        }
    }
}
