// Title: Generate Compact Aztec barcode with custom layers and aspect ratio
// Description: Demonstrates creating a compact Aztec barcode, setting layers count to 2 and aspect ratio to 1.1, then saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure Aztec barcode parameters such as SymbolMode, LayersCount, and AspectRatio using the BarcodeGenerator class. Typical use cases include generating high‑density 2‑D barcodes for mobile or document scanning applications. Developers often need to customize these settings to meet size constraints or scanning reliability requirements.
// Prompt: Create Aztec barcode Compact with LayersCount 2, AspectRatio 1.1, and save PNG.
// Tags: aztec, barcode, generation, compact, layerscount, aspectratio, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a compact Aztec barcode with specific parameters and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "AztecCompactLayers2.png");

        // Initialize the barcode generator for Aztec symbology with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "Sample"))
        {
            // Set the Aztec barcode to compact mode.
            generator.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.Compact;

            // Configure the number of layers (size) for the barcode.
            generator.Parameters.Barcode.Aztec.LayersCount = 2;

            // Adjust the aspect ratio to control the barcode's width‑to‑height proportion.
            generator.Parameters.Barcode.Aztec.AspectRatio = 1.1f;

            // Save the generated barcode as a PNG image to the specified file path.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Aztec barcode saved to: {outputFile}");
    }
}