// Title: Generate Code93 Barcode with Forced Checksum and Save as PNG
// Description: This example creates a Code93 barcode, forces checksum calculation, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode generation for Code93 symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and barcode parameters such as IsChecksumEnabled. Typical scenarios include creating machine-readable labels with mandatory checksum validation. Developers often need to control checksum behavior and export barcodes to common image formats.
// Prompt: Generate a Code93 barcode with checksum forced on using EnableChecksum.Yes and save the image file.
// Tags: code93, checksum, barcode generation, png, aspose.barcode, image output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code93 barcode with checksum forced on and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, enables checksum, saves the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code93.png");

        // Initialize the barcode generator for Code93 symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code93, "123456789"))
        {
            // Force checksum calculation by setting the checksum option to Yes.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}