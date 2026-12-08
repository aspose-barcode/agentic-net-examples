// Title: Generate Aztec barcode with automatic symbol mode and save as PNG
// Description: Demonstrates creating an Aztec barcode using Aspose.BarCode with SymbolMode set to Auto and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure Aztec symbology parameters such as SymbolMode. It shows the typical use case of generating a barcode image for display or printing, using the BarcodeGenerator class and related parameter objects. Developers working with barcode creation often need to adjust symbology settings and export images in various formats.
// Prompt: Generate an Aztec barcode using SymbolMode Auto with default settings and save as PNG.
// Tags: aztec, barcode, generation, symbolmode, png, aspose.barcode, encode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Aztec barcode with automatic symbol mode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures SymbolMode, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "AztecAuto.png";

        // Initialize the barcode generator with Aztec symbology and the data to encode.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "Hello World"))
        {
            // Set SymbolMode to Auto so the generator chooses the optimal Aztec symbol size.
            generator.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.Auto;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Aztec barcode saved to {outputPath}");
    }
}