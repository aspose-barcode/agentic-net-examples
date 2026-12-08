// Title: Generate DotCode and QR Code with error correction settings
// Description: Demonstrates creating a DotCode barcode (which automatically uses Reed‑Solomon error correction) and a QR Code with an explicit high error‑correction level.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the BarcodeGenerator class, EncodeTypes enumeration, and barcode parameter configuration. Typical use cases include producing machine‑readable symbols for inventory, tracking, or mobile scanning, where developers often need to control dimensions, layout, and error‑correction settings to meet reliability requirements.
// Prompt: Provide configuration to set DotCode error correction level for improved data integrity.
// Tags: dotcode, qr, error-correction, barcode-generation, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a DotCode barcode and a QR Code with high error correction.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates the barcodes, saves them as PNG files, and writes the output paths to the console.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // ------------------------------------------------------------
        // Generate a DotCode barcode.
        // Note: DotCode does not expose a separate error‑correction property;
        // it internally applies Reed‑Solomon error correction automatically.
        // ------------------------------------------------------------
        using (var dotGen = new BarcodeGenerator(EncodeTypes.DotCode, "SampleData"))
        {
            // Set the size of each dot (module) in pixels.
            dotGen.Parameters.Barcode.XDimension.Pixels = 10;

            // Configure the number of columns for the DotCode layout (example value).
            dotGen.Parameters.Barcode.DotCode.Columns = 18;

            // Build the full file path for the PNG image.
            string dotPath = Path.Combine(outputDir, "dotcode.png");

            // Save the generated barcode as a PNG file.
            dotGen.Save(dotPath, BarCodeImageFormat.Png);

            // Inform the user where the file was saved.
            Console.WriteLine($"DotCode saved to {dotPath}");
        }

        // ------------------------------------------------------------
        // Generate a QR Code with explicit high error correction (Level H).
        // ------------------------------------------------------------
        using (var qrGen = new BarcodeGenerator(EncodeTypes.QR, "SampleData"))
        {
            // Set the size of each QR module in pixels.
            qrGen.Parameters.Barcode.XDimension.Pixels = 10;

            // Specify the desired error correction level.
            qrGen.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;

            // Build the full file path for the PNG image.
            string qrPath = Path.Combine(outputDir, "qr_h.png");

            // Save the QR Code as a PNG file.
            qrGen.Save(qrPath, BarCodeImageFormat.Png);

            // Inform the user where the file was saved.
            Console.WriteLine($"QR Code with high error correction saved to {qrPath}");
        }
    }
}