// Title: Load barcode from memory stream and retrieve placement region
// Description: Demonstrates generating a QR barcode into a MemoryStream, then reading it directly from the stream to obtain barcode placement information without writing to disk.
// Category-Description: This example belongs to the Aspose.BarCode image processing and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for decoding them directly from streams. Developers often need to work with in‑memory images for web services, APIs, or automated pipelines where disk I/O is undesirable. The key classes demonstrated are BarcodeGenerator, BarCodeReader, BarCodeResult, and related region properties.
// Prompt: Load image data from a memory stream and extract barcode placement region without saving to disk.
// Tags: qr, barcode, generation, recognition, memorystream, placement, region, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a QR barcode in memory and extracting its placement region using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a QR code, reads it from a memory stream, and prints region details.
    /// </summary>
    static void Main()
    {
        // Create a BarcodeGenerator for QR code with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "SampleText"))
        {
            // Prepare a memory stream to hold the generated barcode image
            using (var barcodeStream = new MemoryStream())
            {
                // Save the generated barcode as PNG into the memory stream
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
                // Reset stream position to the beginning for reading
                barcodeStream.Position = 0;

                // Initialize a BarCodeReader to decode QR codes from the memory stream
                using (var reader = new BarCodeReader(barcodeStream, DecodeType.QR))
                {
                    // Read all barcode results from the stream
                    BarCodeResult[] results = reader.ReadBarCodes();
                    foreach (BarCodeResult result in results)
                    {
                        // Output basic barcode information
                        Console.WriteLine($"CodeType: {result.CodeTypeName}");
                        Console.WriteLine($"CodeText: {result.CodeText}");

                        // Output placement region details
                        Console.WriteLine($"Quadrangle: {result.Region.Quadrangle}");
                        Console.WriteLine($"Angle: {result.Region.Angle}");
                        Console.WriteLine($"Rectangle: {result.Region.Rectangle}");

                        // Output each point defining the region
                        foreach (var pt in result.Region.Points)
                        {
                            Console.WriteLine($"Point: {pt}");
                        }
                    }
                }
            }
        }
    }
}