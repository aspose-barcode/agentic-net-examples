// Title: Generate Auto DotCode barcode and save as PNG
// Description: Demonstrates creating an Auto DotCode barcode with specific text, column count, and aspect ratio, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure DotCode parameters using the BarcodeGenerator class. Typical use cases include encoding data in DotCode for inventory, tracking, or authentication purposes. Developers often need to set properties such as Columns and AspectRatio before saving the barcode in common image formats.
// Prompt: Generate an Auto DotCode barcode with text 'Epsilon', columns 9, aspect ratio 2.0, and save PNG.
// Tags: dotcode, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DotCode barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define a temporary directory for the output file.
        string outputDir = Path.Combine(Path.GetTempPath(), "DotCodeExample");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the PNG image.
        string outputPath = Path.Combine(outputDir, "DotCode_Epsilon.png");

        // Initialize the barcode generator with DotCode symbology and the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "Epsilon"))
        {
            // Set DotCode-specific parameters: number of columns and aspect ratio.
            generator.Parameters.Barcode.DotCode.Columns = 9;
            generator.Parameters.Barcode.DotCode.AspectRatio = 2.0f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}