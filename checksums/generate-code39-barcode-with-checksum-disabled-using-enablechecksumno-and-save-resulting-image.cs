// Title: Generate Code39 barcode without checksum
// Description: Demonstrates creating a Code39 barcode with checksum disabled and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Code39FullASCII to produce barcodes. Typical use cases include creating printable labels, inventory tags, or shipping marks where checksum validation is not required. Developers often need to control checksum settings, image format, and output location when integrating barcode creation into automated workflows.
// Prompt: Generate a Code39 barcode with checksum disabled using EnableChecksum.No and save the resulting image.
// Tags: code39, checksum, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code39 barcode with checksum disabled and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Code39_NoChecksum.png");

        // Create a BarcodeGenerator for Code39FullASCII symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, "CODE39"))
        {
            // Disable checksum calculation for the barcode.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.No;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}