// Title: Generate Compact Aztec Barcode with Custom Layers and Error Correction
// Description: Demonstrates how to create a compact Aztec barcode, configure its layers count and error correction level, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of the BarcodeGenerator class with Aztec symbology. It shows how to adjust Aztec-specific parameters such as SymbolMode, LayersCount, and ErrorLevel, which are common tasks when developers need high‑density 2‑D barcodes for compact data encoding. Typical use cases include embedding small amounts of data in limited space, such as mobile tickets or IoT tags.
// Prompt: Create Aztec barcode Compact, LayersCount 3, ErrorLevel 20, and save PNG.
// Tags: aztec,compact,layerscount,errorlevel,barcode,generation,png,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a compact Aztec barcode with specific
/// layers count and error correction level, then saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AztecCompactLayers3Error20.png");
        // Text to encode in the barcode.
        string codeText = "Sample";

        // Initialize the barcode generator for Aztec symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, codeText))
        {
            // Configure the barcode to use Compact mode (smaller size).
            generator.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.Compact;
            // Set the number of layers; maximum 3 for compact mode.
            generator.Parameters.Barcode.Aztec.LayersCount = 3;
            // Define the error correction level (range 5‑95).
            generator.Parameters.Barcode.Aztec.ErrorLevel = 20;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}