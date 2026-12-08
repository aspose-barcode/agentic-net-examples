// Title: Generate Code11 barcode with checksum enabled and save as PNG
// Description: Demonstrates creating a Code11 barcode, forcing checksum calculation, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as checksum and X-dimension using the BarcodeGenerator class. Typical use cases include generating machine-readable identifiers for inventory, tracking, or labeling systems where Code11 symbology is required. Developers often need to enable checksum to ensure data integrity and export the barcode to common image formats.
// Prompt: Generate a Code11 barcode with checksum forced on using EnableChecksum.Yes and save the image.
// Tags: code11, checksum, barcode generation, png, aspose.barcode, x-dimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code11 barcode with checksum enabled and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code11.png");

        // Initialize the barcode generator with Code11 symbology and the data to encode
        using (var generator = new BarcodeGenerator(EncodeTypes.Code11, "123456"))
        {
            // Force checksum calculation for Code11
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Set the X-dimension (module width) to 2 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Code11 barcode saved to: {outputPath}");
    }
}