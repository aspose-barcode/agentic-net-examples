// Title: Generate Code 39 Barcodes with Optional Checksum
// Description: Demonstrates how to create Code 39 barcodes using Aspose.BarCode, saving PNG images with checksum disabled and enabled.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It showcases the use of EncodeTypes, BarcodeGenerator, and the Parameters.Barcode.IsChecksumEnabled property to control checksum calculation. Typical scenarios include generating machine‑readable labels for inventory, shipping, or asset tracking where Code 39 is required, and developers often need to toggle checksum validation based on system specifications.
// Prompt: Produce a sample project demonstrating generation of Code 39 barcodes with optional checksum both enabled and disabled.
// Tags: code39, barcode, generation, checksum, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Sample program that creates Code 39 barcodes with and without checksum using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates two PNG images: one without checksum and one with checksum.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary output folder
        string outputDir = Path.Combine(Path.GetTempPath(), "Code39Sample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);
        Console.WriteLine("Output directory: " + outputDir);

        // ------------------------------------------------------------
        // Generate Code 39 barcode without checksum
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, "CODE39"))
        {
            // Disable checksum calculation
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.No;

            // Define output file path
            string filePath = Path.Combine(outputDir, "Code39_NoChecksum.png");

            // Save the barcode image as PNG
            generator.Save(filePath, BarCodeImageFormat.Png);
            Console.WriteLine("Saved barcode without checksum: " + filePath);
        }

        // ------------------------------------------------------------
        // Generate Code 39 barcode with checksum
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, "CODE39"))
        {
            // Enable checksum calculation
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Define output file path
            string filePath = Path.Combine(outputDir, "Code39_WithChecksum.png");

            // Save the barcode image as PNG
            generator.Save(filePath, BarCodeImageFormat.Png);
            Console.WriteLine("Saved barcode with checksum: " + filePath);
        }
    }
}