// Title: Generate GS1 Micro PDF417 barcode with linked flag and save as PNG
// Description: Demonstrates enabling the IsLinked flag for a GS1 Micro PDF417 barcode, configuring dimensions, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use BarcodeGenerator with EncodeTypes.GS1MicroPdf417. It shows setting barcode parameters such as XDimension, column count, and the IsLinked property, which are common tasks when creating GS1 Micro PDF417 symbols for inventory or logistics applications. Developers often need to customize these settings to meet scanning requirements and output formats.
// Prompt: Enable IsLinked flag for GS1 Micro PDF417, set EncodeTypes.GS1MicroPdf417, generate barcode, and save PNG.
// Tags: gs1 micro pdf417, barcode generation, islinked, png output, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Micro PDF417 barcode with the IsLinked flag enabled
/// and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "GS1MicroPdf417_IsLinked.png");

        // Create a BarcodeGenerator for GS1 Micro PDF417 with the sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1MicroPdf417, "(01)12345678901231(240)ABCD123456789012345"))
        {
            // Set the X-dimension (module width) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Configure PDF417-specific settings: number of columns
            generator.Parameters.Barcode.Pdf417.Columns = 4;

            // Enable the IsLinked flag to link macro PDF417 segments
            generator.Parameters.Barcode.Pdf417.IsLinked = true;

            // Save the generated barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}