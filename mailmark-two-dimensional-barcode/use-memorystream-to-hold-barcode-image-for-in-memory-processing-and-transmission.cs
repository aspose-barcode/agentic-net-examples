// Title: In‑Memory Barcode Generation and Recognition using Aspose.BarCode
// Description: Demonstrates creating a Code128 barcode, storing it in a MemoryStream, and decoding it without writing to disk.
// Category-Description: This example belongs to the Aspose.BarCode in‑memory processing category, showcasing how to generate barcodes with BarcodeGenerator, save them to a MemoryStream, and read them using BarCodeReader. Typical use cases include transmitting barcode images over network streams, embedding them in documents, or processing them in web services where disk I/O is undesirable. Developers often need to work with EncodeTypes, BarCodeImageFormat, and DecodeType classes for such scenarios.
/// Prompt: Use a MemoryStream to hold the barcode image for in‑memory processing and transmission.
/// Tags: barcode, code128, memorystream, in-memory, generation, recognition, aspnet, aspnetcore, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a Code128 barcode, storing it in a MemoryStream, and decoding it using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates, saves, and reads a barcode entirely in memory.
    /// </summary>
    static void Main()
    {
        // Define the text to encode in the barcode.
        string codeText = "1234567890";

        // Create a MemoryStream to hold the generated barcode image.
        using (var memoryStream = new MemoryStream())
        {
            // Initialize the barcode generator with Code128 symbology.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Set the X-dimension (module width) of the barcode.
                generator.Parameters.Barcode.XDimension.Point = 2f;

                // Save the barcode image as PNG into the memory stream.
                generator.Save(memoryStream, BarCodeImageFormat.Png);
            }

            // Reset the stream position to the beginning before reading.
            memoryStream.Position = 0;

            // Initialize a barcode reader that can decode all supported types.
            using (var reader = new BarCodeReader(memoryStream, DecodeType.AllSupportedTypes))
            {
                // Iterate through all detected barcodes and output their type and text.
                foreach (var result in reader.ReadBarCodes())
                {
                    Console.WriteLine($"Detected Type: {result.CodeTypeName}, Text: {result.CodeText}");
                }
            }
        }
    }
}