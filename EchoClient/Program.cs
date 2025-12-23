using System;
using System.Net;
using System.Net.Sockets;

string server = "tcpbin.com";
int port = 4242;
string message = "Ciao";

// Connessione al server TCP
using TcpClient client = new TcpClient(server, port);
    
Console.WriteLine($"Connesso al server {server} sulla porta {port}.");
Console.WriteLine($"Porta locale: {((IPEndPoint)client.Client.LocalEndPoint).Port}");

// Flusso di rete di basso livello (legge e scrive bytes)
using (NetworkStream stream = client.GetStream())
// Lettore per leggere la risposta dal server in formato testo basato sullo
// stream di rete (di basso livello)
using (StreamReader reader = new StreamReader(stream))
// Lettore per scrivere la richiesta al server in formato testo basato sullo
// stream di rete (di basso livello)
using (StreamWriter writer = new StreamWriter(stream))
{
    // Assicura che i dati vengano inviati immediatamente altrimenti verrebbero
    // bufferizzati e inviati quando il buffer è pieno o lo stream viene chiuso
    writer.AutoFlush = true;

    // Invio del messaggio
    writer.WriteLine(message);
    Console.WriteLine($"Messaggio inviato: {message}");

    // Lettura della risposta
    string? response = reader.ReadLine();
    Console.WriteLine($"Risposta ricevuta: {response}");
}

Console.WriteLine("Connessione chiusa.");
