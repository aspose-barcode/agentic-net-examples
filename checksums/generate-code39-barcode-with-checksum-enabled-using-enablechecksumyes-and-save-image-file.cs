// Title: Generate Code39FullASCII barcode with checksum and save as PNG
// Description: Demonstrates creating a Code39FullASCII barcode with checksum enabled using Aspose.BarCode and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It showcases the use of EncodeTypes, BarcodeGenerator, and generator parameters such as IsChecksumEnabled. Typical scenarios include generating machine-readable identifiers for inventory, shipping, or asset tracking where checksum validation is required. Developers often need to configure symbology settings and export the result to common image formats.
// Prompt: Generate a Code39 barcode with checksum enabled using EnableChecksum.Yes and save the image file.
// Tags: code39, checksum, barcode, generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code39FullASCII barcode with checksum enabled
/// and saves it as a PNG image using the Aspose.BarCode library.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code39FullASCII_WithChecksum.png");

        // Create a BarcodeGenerator for the Code39FullASCII symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, "123ABC"))
        {
            // Enable checksum calculation for the barcode.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}