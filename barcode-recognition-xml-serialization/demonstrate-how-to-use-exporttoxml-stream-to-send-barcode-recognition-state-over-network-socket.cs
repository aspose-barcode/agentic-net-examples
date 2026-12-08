// Title: Export barcode recognition state to XML and transmit via TCP socket
// Description: This example generates a QR barcode, exports its recognition state to XML, and sends it over a TCP connection, then imports the state on the server side to perform recognition.
// Category-Description: Demonstrates Aspose.BarCode recognition state serialization using ExportToXml and ImportFromXml. Covers key classes such as BarcodeGenerator, BarCodeReader, and network I/O with TcpListener/TcpClient. Useful for developers needing to transfer barcode settings or recognition results between services or processes.
// Prompt: Demonstrate how to use ExportToXml(Stream) to send barcode recognition state over a network socket.
// Tags: qr, barcode, export, xml, tcp, network, recognition, aspose.barcode

using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing.Imaging;

/// <summary>
/// Shows how to export a barcode recognition state to XML, transmit it over a TCP socket,
/// and import the state on the receiving side to perform barcode recognition.
/// </summary>
class Program
{
    /// <summary>
    /// Application entry point.
    /// </summary>
    static void Main()
    {
        // Generate a QR barcode and keep its image bytes in memory.
        byte[] barcodeImageBytes;
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "SampleText"))
        {
            using (var imgStream = new MemoryStream())
            {
                generator.Save(imgStream, BarCodeImageFormat.Png);
                barcodeImageBytes = imgStream.ToArray();
            }
        }

        // Create a BarCodeReader for the generated image.
        using (var imageStream = new MemoryStream(barcodeImageBytes))
        using (var reader = new BarCodeReader(imageStream, DecodeType.QR))
        {
            // Configure recognition settings.
            reader.BarcodeSettings.StripFNC = true;
            reader.QualitySettings.XDimension = XDimensionMode.Small;

            // Export the recognition state to a memory stream as XML.
            using (var stateStream = new MemoryStream())
            {
                reader.ExportToXml(stateStream);
                stateStream.Position = 0; // Reset for reading.

                // Set up a TCP listener (server) on localhost.
                using (var listener = new TcpListener(IPAddress.Loopback, 5000))
                {
                    listener.Start();

                    // Client task: connect to the server and send the XML state.
                    Task clientTask = Task.Run(() =>
                    {
                        using (var client = new TcpClient())
                        {
                            client.Connect(IPAddress.Loopback, 5000);
                            using (var netStream = client.GetStream())
                            {
                                stateStream.CopyTo(netStream);
                            }
                        }
                    });

                    // Server accepts the client and reads the XML state.
                    using (var serverClient = listener.AcceptTcpClient())
                    using (var netStream = serverClient.GetStream())
                    using (var receivedState = new MemoryStream())
                    {
                        netStream.CopyTo(receivedState);
                        receivedState.Position = 0; // Reset for import.

                        // Import the recognition state from the received XML.
                        using (var importedReader = BarCodeReader.ImportFromXml(receivedState))
                        {
                            // The image itself is not stored in the XML; provide it explicitly.
                            using (var imgForImport = new MemoryStream(barcodeImageBytes))
                            {
                                importedReader.SetBarCodeImage(imgForImport);

                                // Perform recognition using the imported settings.
                                var results = importedReader.ReadBarCodes();
                                Console.WriteLine($"Barcodes recognized after import: {results.Length}");
                                foreach (var result in results)
                                {
                                    Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                                }
                            }
                        }
                    }

                    // Ensure the client task completes before shutting down the listener.
                    clientTask.Wait();
                    listener.Stop();
                }
            }
        }
    }
}