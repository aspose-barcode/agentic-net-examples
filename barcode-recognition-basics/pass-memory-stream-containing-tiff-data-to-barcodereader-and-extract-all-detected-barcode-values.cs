// Title: Read barcodes from a TIFF memory stream using Aspose.BarCode
// Description: Demonstrates generating a Code128 barcode, saving it as a TIFF image in a memory stream, and then reading all barcodes from that stream.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows how to use BarcodeGenerator to create an image, BarCodeImageFormat.Tiff for image format, and BarCodeReader with DecodeType.AllSupportedTypes to detect multiple symbologies in a stream. Developers often need to process in‑memory images without writing to disk, such as scanning uploaded files or handling image data in web services.
// Prompt: Pass a memory stream containing TIFF data to BarCodeReader and extract all detected barcode values.
// Tags: barcode generation, barcode recognition, tiff, memory stream, code128, all symbologies, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a Code128 barcode, stores it in a TIFF memory stream,
/// and then reads all detected barcodes from that stream using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a barcode, writes it to a TIFF stream, and extracts barcode values.
    /// </summary>
    static void Main()
    {
        // Generate a sample Code128 barcode and save it as a TIFF image into a memory stream.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            using (var tiffStream = new MemoryStream())
            {
                // Save the generated barcode image to the memory stream in TIFF format.
                generator.Save(tiffStream, BarCodeImageFormat.Tiff);

                // Reset the stream position to the beginning before reading.
                tiffStream.Position = 0;

                // Initialize the barcode reader to scan the TIFF stream for all supported types.
                using (var reader = new BarCodeReader(tiffStream, DecodeType.AllSupportedTypes))
                {
                    // Perform the recognition and retrieve all detected barcode results.
                    var results = reader.ReadBarCodes();

                    // Output the detection results to the console.
                    if (results.Length == 0)
                    {
                        Console.WriteLine("No barcodes detected.");
                    }
                    else
                    {
                        foreach (var result in results)
                        {
                            Console.WriteLine($"Detected: Type={result.CodeTypeName}, Text={result.CodeText}");
                        }
                    }
                }
            }
        }
    }
}