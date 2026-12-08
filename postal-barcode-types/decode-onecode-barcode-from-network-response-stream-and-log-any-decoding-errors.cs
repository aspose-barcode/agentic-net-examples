// Title: Decode OneCode barcode from a memory stream and handle errors
// Description: Demonstrates decoding a OneCode barcode received as a network stream using Aspose.BarCode, and logging any decoding errors.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with DecodeType.OneCode to read OneCode symbology from a stream. It shows typical steps: creating a stream, initializing the reader, processing results, and handling unsupported recognition scenarios. Developers working with barcode scanning, especially for OneCode, can reference this pattern for integrating barcode decoding into network or file streams.
// Prompt: Decode a OneCode barcode from a network response stream and log any decoding errors.
// Tags: onecode, barcode, decoding, recognition, stream, aspose.barcode, error-handling

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a OneCode barcode, simulates receiving it via a network stream,
/// decodes the barcode using Aspose.BarCode, and logs any errors encountered during decoding.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it from a stream, and outputs decoding results.
    /// </summary>
    static void Main()
    {
        // Simulate receiving a barcode image from a network response stream
        MemoryStream networkStream = GenerateOneCodeBarcode();

        try
        {
            // Initialize the barcode reader for OneCode symbology using the stream
            using (var reader = new BarCodeReader(networkStream, DecodeType.OneCode))
            {
                // Attempt to read all barcodes present in the stream
                BarCodeResult[] results = reader.ReadBarCodes();

                if (results.Length == 0)
                {
                    // No barcode detected – OneCode recognition may be unsupported in the current environment
                    Console.WriteLine("No barcode detected (expected — OneCode recognition unsupported).");
                }
                else
                {
                    // Iterate through each detected barcode and display its details
                    foreach (var result in results)
                    {
                        Console.WriteLine($"CodeText: {result.CodeText}");
                        Console.WriteLine($"CodeTypeName: {result.CodeTypeName}");
                        Console.WriteLine($"ReadingQuality: {result.ReadingQuality}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Log any exceptions that occur during the decoding process
            Console.WriteLine($"Decoding error: {ex.Message}");
        }
        finally
        {
            // Ensure the memory stream is properly disposed
            networkStream.Dispose();
        }
    }

    // Generates a OneCode barcode image and returns it as a MemoryStream
    static MemoryStream GenerateOneCodeBarcode()
    {
        // Valid OneCode codetext: 20 digits with second digit between 0 and 4
        const string oneCodeText = "12345678901234567890";

        var stream = new MemoryStream();

        // Create a barcode generator for OneCode with the specified text
        using (var generator = new BarcodeGenerator(EncodeTypes.OneCode, oneCodeText))
        {
            // Optional: set image parameters such as X-dimension in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            // Save the generated barcode image to the memory stream in PNG format
            generator.Save(stream, BarCodeImageFormat.Png);
        }

        // Reset stream position to the beginning for reading
        stream.Position = 0;
        return stream;
    }
}