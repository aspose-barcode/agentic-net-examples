// Title: Export DataMatrix barcode to JPEG memory stream
// Description: Demonstrates generating a DataMatrix barcode and saving it as a JPEG image into a memory stream, suitable for sending in an HTTP response.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showing how to create barcodes programmatically using the BarcodeGenerator class with EncodeTypes and save them in various image formats via BarCodeImageFormat. Typical scenarios include generating barcodes on-the-fly for web APIs, embedding them in documents, or returning them directly in HTTP responses. Developers often need to work with memory streams to avoid temporary files and to integrate barcode images into web services.
// Prompt: Export a DataMatrix barcode to a memory stream in JPEG format for HTTP response.
// Tags: datamatrix, barcode, export, jpeg, memory-stream, http-response, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates exporting a DataMatrix barcode to a JPEG memory stream for HTTP response.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates the barcode and writes its size to the console.
    /// </summary>
    static void Main(string[] args)
    {
        // Text to be encoded in the DataMatrix barcode
        string codeText = "Aspose DataMatrix";

        // Initialize the barcode generator with DataMatrix symbology and the desired text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, codeText))
        {
            // Create a memory stream to hold the generated JPEG image
            using (MemoryStream memoryStream = new MemoryStream())
            {
                // Save the barcode image to the memory stream in JPEG format
                generator.Save(memoryStream, BarCodeImageFormat.Jpeg);

                // Output the size of the generated JPEG image
                Console.WriteLine($"Generated DataMatrix JPEG size: {memoryStream.Length} bytes");

                // Reset the stream position to the beginning for subsequent reading (e.g., HTTP response)
                memoryStream.Position = 0;
            }
        }
    }
}