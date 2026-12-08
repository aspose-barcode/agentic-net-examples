// Title: Write GIF barcode to network stream using BarcodeGenerator.Save
// Description: Demonstrates generating a Code128 barcode as a GIF image and transmitting it over a TCP network stream in real time.
// Category-Description: This example belongs to the Aspose.BarCode generation and image output category. It shows how to use BarcodeGenerator with EncodeTypes and BarCodeImageFormat to create barcode images, and how to send the generated image through sockets. Developers working with barcode generation for web services, real‑time data feeds, or networked devices often need to stream barcode images directly without intermediate files; this snippet illustrates that common workflow.
// Prompt: Use BarcodeGenerator.Save to write a GIF image to a network stream for real‑time transmission.
// Tags: barcode generation, code128, gif, network stream, tcp, aspose.barcode, save, real-time transmission

using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode as a GIF image and streams it over a TCP connection.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Starts a TCP listener, generates a barcode, sends it to the client, and displays transfer statistics.
    /// </summary>
    static void Main()
    {
        const int port = 5000;

        // Start a background task that acts as a simple TCP server to receive the barcode image.
        var serverTask = Task.Run(() =>
        {
            // Create a listener bound to the loopback address and specified port.
            using (var listener = new TcpListener(IPAddress.Loopback, port))
            {
                listener.Start();

                // Accept a single client connection.
                using (var serverClient = listener.AcceptTcpClient())
                // Obtain the network stream for reading incoming data.
                using (var networkStream = serverClient.GetStream())
                // Buffer the received bytes in memory.
                using (var received = new MemoryStream())
                {
                    // Copy all data from the network stream into the memory buffer.
                    networkStream.CopyTo(received);
                    Console.WriteLine($"Server received {received.Length} bytes of GIF barcode.");
                }

                listener.Stop();
            }
        });

        // Give the server a moment to start listening before the client connects.
        Task.Delay(100).Wait();

        // Create a TCP client that connects to the server.
        using (var client = new TcpClient())
        {
            client.Connect(IPAddress.Loopback, port);

            // Obtain the client-side network stream for sending data.
            using (var clientStream = client.GetStream())
            // Memory stream to hold the generated barcode image.
            using (var memoryStream = new MemoryStream())
            {
                // Generate a Code128 barcode and save it as a GIF into the memory stream.
                using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
                {
                    generator.Save(memoryStream, BarCodeImageFormat.Gif);
                }

                // Reset the stream position to the beginning before copying.
                memoryStream.Position = 0;
                // Transfer the barcode image to the server via the network stream.
                memoryStream.CopyTo(clientStream);
                clientStream.Flush();

                Console.WriteLine($"Client sent {memoryStream.Length} bytes of GIF barcode.");
            }
        }

        // Wait for the server task to complete processing.
        serverTask.Wait();
    }
}