// Title: Generate Code128 barcode with checksum always shown in human‑readable text
// Description: Demonstrates how to create a Code128 barcode, force the checksum to appear in the human‑readable caption, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical scenarios include creating machine‑readable barcodes for inventory, shipping, or retail where the checksum must be visible to users. Developers often need to customize barcode appearance and export formats, and this snippet shows a concise pattern for doing so.
// Prompt: Generate a Code128 barcode with checksum always shown in human‑readable text (ChecksumAlwaysShow = true) and save the image.
// Tags: code128, checksum, human‑readable, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with the checksum always displayed
/// in the human‑readable text and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        // Ensure the directory exists.
        Directory.CreateDirectory(outputDir);
        // Build the full path for the output PNG file.
        string outputPath = Path.Combine(outputDir, "code128_checksum.png");

        // Create a barcode generator for Code128 with the data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Configure the generator to always show the checksum in the human‑readable text.
            generator.Parameters.Barcode.ChecksumAlwaysShow = true;
            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}