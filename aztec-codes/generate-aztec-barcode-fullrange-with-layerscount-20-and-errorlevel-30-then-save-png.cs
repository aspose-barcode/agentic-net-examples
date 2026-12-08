// Title: Generate Aztec FullRange barcode with custom layers and error level
// Description: Demonstrates creating an Aztec barcode using FullRange mode, setting LayersCount to 20 and ErrorLevel to 30, then saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure Aztec symbology parameters such as SymbolMode, LayersCount, and ErrorLevel. It uses the BarcodeGenerator class and related parameter objects to produce high‑density 2‑D barcodes, a common requirement for secure data encoding in mobile and document workflows. Developers often refer to similar samples for guidance on customizing barcode appearance and error correction settings.
// Prompt: Generate Aztec barcode FullRange with LayersCount 20 and ErrorLevel 30, then save PNG.
// Tags: aztec, barcode, generation, fullrange, layerscount, errorlevel, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Entry point for the Aztec barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates an Aztec barcode in FullRange mode with specific layers and error correction,
    /// saves it as a PNG file, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        // Ensure the output directory exists.
        Directory.CreateDirectory(outputDir);
        // Build the full path for the PNG file to be saved.
        string outputPath = Path.Combine(outputDir, "AztecFullRange.png");

        // Create a barcode generator for the Aztec symbology with sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "Sample"))
        {
            // Configure Aztec-specific parameters.
            generator.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.FullRange;
            generator.Parameters.Barcode.Aztec.LayersCount = 20;
            generator.Parameters.Barcode.Aztec.ErrorLevel = 30;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}