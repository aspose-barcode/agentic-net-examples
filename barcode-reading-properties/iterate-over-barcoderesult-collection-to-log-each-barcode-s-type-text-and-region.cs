// Title: Iterate over BarCodeResult collection to log barcode details
// Description: Demonstrates generating barcode images, reading them with Aspose.BarCode, and logging each barcode's type, text, and region information.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to create barcodes, BarCodeReader to decode them, and BarCodeResult to access decoded data such as symbology, text, and geometric region. Typical scenarios include batch barcode processing, automated verification, and extracting positional data for downstream workflows. Developers working with barcode creation and scanning often need to combine these APIs to validate and log barcode content programmatically.
// Prompt: Iterate over BarCodeResult collection to log each barcode's type, text, and region.
// Tags: barcode symbology, generation, recognition, logging, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Sample program that generates a set of barcodes, reads them back, and logs detailed information
/// about each detected barcode, including its type, decoded text, and region coordinates.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Create a dedicated temporary folder for the generated barcode images.
        string tempFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define a collection of sample barcodes to generate (symbology, text, output file name).
        var samples = new List<(BaseEncodeType encode, string text, string fileName)>
        {
            (EncodeTypes.QR, "Sample QR", "qr.png"),
            (EncodeTypes.Code128, "CODE128", "code128.png"),
            (EncodeTypes.DataMatrix, "DM12345", "datamatrix.png")
        };

        // Generate barcode images and save them to the temporary folder.
        foreach (var sample in samples)
        {
            string filePath = Path.Combine(tempFolder, sample.fileName);
            using (var generator = new BarcodeGenerator(sample.encode, sample.text))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
        }

        // Iterate over each generated image, decode all supported barcodes, and log their details.
        foreach (string filePath in Directory.GetFiles(tempFolder))
        {
            using (var reader = new BarCodeReader(filePath, DecodeType.AllSupportedTypes))
            {
                BarCodeResult[] results = reader.ReadBarCodes();

                // Log information for every barcode detected in the current image.
                foreach (BarCodeResult result in results)
                {
                    var rect = result.Region.Rectangle;
                    Console.WriteLine($"File: {Path.GetFileName(filePath)}");
                    Console.WriteLine($"Type: {result.CodeTypeName}");
                    Console.WriteLine($"Text: {result.CodeText}");
                    Console.WriteLine($"Region: X={rect.X}, Y={rect.Y}, Width={rect.Width}, Height={rect.Height}, Angle={result.Region.Angle}");
                    Console.WriteLine();
                }
            }
        }

        // Optional cleanup (commented out to allow inspection of generated files).
        // Directory.Delete(tempFolder, true);
    }
}