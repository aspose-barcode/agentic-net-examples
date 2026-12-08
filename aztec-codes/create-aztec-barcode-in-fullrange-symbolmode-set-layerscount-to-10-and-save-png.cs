// Title: Generate Aztec Barcode with FullRange SymbolMode and Custom Layers
// Description: Demonstrates creating an Aztec barcode using Aspose.BarCode, configuring FullRange symbol mode and setting the layers count to 10, then saving the image as PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.Aztec to produce Aztec symbols. Typical use cases include encoding data for mobile scanning, secure document tagging, and compact data storage. Developers often need to adjust symbol mode and layer count to meet size or readability requirements, and then export the barcode to common image formats.
// Prompt: Create an Aztec barcode in FullRange SymbolMode, set LayersCount to 10, and save PNG.
// Tags: aztec, barcode, generation, fullrange, layers, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Aztec barcode with FullRange symbol mode,
/// sets a specific layers count, and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AztecFullRangeLayers10.png");

        // Initialize the barcode generator for Aztec symbology with sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "Sample"))
        {
            // Configure the Aztec symbol to use FullRange mode.
            generator.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.FullRange;

            // Set the number of layers in the Aztec code to 10.
            generator.Parameters.Barcode.Aztec.LayersCount = 10;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}