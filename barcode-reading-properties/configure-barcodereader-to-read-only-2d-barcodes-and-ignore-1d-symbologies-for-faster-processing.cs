// Title: Read Only 2D Barcodes with Aspose.BarCodeReader
// Description: Demonstrates configuring BarCodeReader to process only 2D symbologies, ignoring 1D barcodes for faster scanning.
// Category-Description: This example belongs to the Aspose.BarCode reading category, showcasing how to use BarCodeReader with DecodeType.Types2D to filter barcode symbologies. Developers often need to improve performance by limiting recognition to specific barcode families such as QR, DataMatrix, or PDF417. The snippet highlights key classes like BarcodeGenerator, BarCodeReader, and DecodeType, useful for image‑based barcode processing scenarios.
// Prompt: Configure BarCodeReader to read only 2D barcodes and ignore 1D symbologies for faster processing.
// Tags: barcode, 2d, reader, decode, aspose.barcode, qr, image

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a QR code and reading only 2D barcodes using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a QR code image, reads it with BarCodeReader limited to 2D symbologies, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the sample barcode image
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string qrPath = Path.Combine(tempDir, "qr.png");

        // Generate a QR code image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        {
            generator.Save(qrPath, BarCodeImageFormat.Png);
        }

        // Initialize BarCodeReader to decode only 2D barcodes (ignores 1D symbologies)
        using (var reader = new BarCodeReader(qrPath, DecodeType.Types2D))
        {
            Console.WriteLine("Reading 2D barcodes:");
            foreach (var result in reader.ReadBarCodes())
            {
                // Output the type and text of each detected 2D barcode
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // Attempt to delete the temporary files and directory; ignore any errors
        try
        {
            File.Delete(qrPath);
            Directory.Delete(tempDir);
        }
        catch
        {
            // Cleanup failures are non‑critical for this demo
        }
    }
}