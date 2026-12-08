// Title: Generate Aztec Barcode with Auto SymbolMode and 5 Layers, Save as PNG
// Description: This example creates an Aztec barcode using the Auto symbol mode, sets the layers count to 5, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for Aztec symbology. Shows how to configure Aztec-specific parameters such as SymbolMode and LayersCount using the BarcodeGenerator class. Useful for developers needing to produce high‑density Aztec codes for mobile or document scanning applications.
// Prompt: Generate Aztec barcode Auto SymbolMode with LayersCount 5 and save PNG.
// Tags: aztec,barcode,generation,autosymbolmode,layerscount,png,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Aztec barcode with automatic symbol mode,
/// a specific layers count, and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures Aztec settings,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AztecAutoLayers5.png");

        // Initialize the barcode generator for Aztec symbology with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "Sample"))
        {
            // Set the Aztec symbol mode to automatic selection.
            generator.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.Auto;

            // Specify the number of layers (size) for the Aztec code.
            generator.Parameters.Barcode.Aztec.LayersCount = 5;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}