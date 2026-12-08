// Title: Generate Aztec barcode with 50% error correction level
// Description: Demonstrates creating an Aztec barcode with a 50% error correction level using default settings and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as error correction for Aztec symbology. It uses the BarcodeGenerator class and its Parameters property to customize the barcode before saving. Developers often need to generate barcodes with specific error correction levels for reliable scanning in various environments.
// Prompt: Create Aztec barcode using ErrorLevel 50 percent, default settings, and store the generated PNG file.
// Tags: aztec, errorlevel, barcode generation, png, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Aztec barcode with a 50% error correction level and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AztecErrorLevel50.png");

        // Create a BarcodeGenerator for Aztec symbology with the text "Sample".
        using (var generator = new BarcodeGenerator(EncodeTypes.Aztec, "Sample"))
        {
            // Set the Aztec error correction level to 50 percent.
            generator.Parameters.Barcode.Aztec.ErrorLevel = 50;

            // Save the generated barcode image as PNG to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}