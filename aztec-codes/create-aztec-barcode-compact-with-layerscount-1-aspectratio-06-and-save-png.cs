// Title: Create Compact Aztec barcode with custom layers and aspect ratio
// Description: Demonstrates generating a compact Aztec barcode, setting the layers count to 1 and aspect ratio to 0.6, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure Aztec barcode parameters such as SymbolMode, LayersCount, and AspectRatio using the BarcodeGenerator class. Typical use cases include creating high‑density 2‑D barcodes for mobile or document scanning applications. Developers often need to customize these settings to meet size constraints or scanning requirements.
// Prompt: Create Aztec barcode Compact with LayersCount 1, AspectRatio 0.6, and save PNG.
// Tags: aztec, compact, layerscount, aspectratio, png, generation, aspose.barcode, barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a compact Aztec barcode with specific settings
/// and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AztecCompact.png");

        // Initialize the barcode generator for the Aztec symbology with sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "Sample"))
        {
            // Configure the Aztec barcode to use Compact mode.
            generator.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.Compact;

            // Set the number of layers to 1 (minimum for compact mode).
            generator.Parameters.Barcode.Aztec.LayersCount = 1;

            // Adjust the aspect ratio to 0.6 to control barcode dimensions.
            generator.Parameters.Barcode.Aztec.AspectRatio = 0.6f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Aztec barcode saved to {outputPath}");
    }
}