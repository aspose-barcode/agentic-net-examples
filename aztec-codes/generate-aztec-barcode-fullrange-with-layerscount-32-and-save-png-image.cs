// Title: Generate Aztec FullRange Barcode with 32 Layers and Save as PNG
// Description: Creates an Aztec barcode using FullRange mode with 32 layers, sets pixel dimensions, and saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to configure Aztec symbology parameters such as SymbolMode and LayersCount. It shows typical usage of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat for creating high‑density Aztec barcodes, a common requirement for compact data encoding in mobile and IoT applications.
// Prompt: Generate Aztec barcode FullRange with LayersCount 32 and save PNG image.
// Tags: aztec,barcode,generation,fullrange,layerscount,png,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creation of an Aztec barcode in FullRange mode with 32 layers
/// and saving the result as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AztecFullRangeLayers32.png");

        // Text to encode in the Aztec barcode.
        string codeText = "Sample Aztec FullRange 32 layers";

        // Initialize the barcode generator with Aztec symbology and the specified text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, codeText))
        {
            // Set Aztec-specific parameters: FullRange mode and 32 layers for higher data capacity.
            generator.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.FullRange;
            generator.Parameters.Barcode.Aztec.LayersCount = 32;

            // Define the size of each module (pixel) in the generated image.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}