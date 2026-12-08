// Title: Generate Code93 Barcode with Default Checksum and Save as PNG
// Description: This example creates a Code93 barcode using the default checksum setting and saves it as a PNG image file.
// Category-Description: Demonstrates basic barcode generation using Aspose.BarCode. It covers the BarcodeGenerator class, setting checksum options via EnableChecksum, and exporting the result with BarCodeImageFormat. Useful for developers needing quick creation of Code93 barcodes for labeling, inventory, or tracking systems.
// Prompt: Generate a Code93 barcode with default checksum (EnableChecksum.Default) and save the barcode image.
// Tags: code93,barcode,generation,checksum,aspose.barcode,png,example

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Sample program that generates a Code93 barcode with the default checksum
/// and saves it as a PNG image file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code93.png");

        // Create a BarcodeGenerator for Code93 symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code93, "123456789"))
        {
            // Apply the default checksum setting (no explicit enable/disable).
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Default;

            // Save the generated barcode image as PNG to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Code93 barcode saved to: {outputPath}");
    }
}