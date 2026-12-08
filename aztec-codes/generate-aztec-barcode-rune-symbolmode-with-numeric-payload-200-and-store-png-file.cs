// Title: Generate Aztec Rune barcode with numeric payload
// Description: Demonstrates creating an Aztec barcode in Rune SymbolMode using a numeric payload of 200 and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure Aztec barcode parameters such as SymbolMode. It shows usage of the BarcodeGenerator class, EncodeTypes enumeration, and AztecSymbolMode property to produce a specific barcode variant. Developers working with 2‑D barcodes often need to customize symbology settings and export the result to common image formats like PNG.
// Prompt: Generate Aztec barcode Rune SymbolMode with numeric payload 200 and store PNG file.
// Tags: aztec, rune, symbolmode, barcode generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Aztec barcode in Rune SymbolMode with a numeric payload and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures SymbolMode, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Environment.CurrentDirectory, "AztecRune200.png");

        // Initialize the barcode generator for Aztec symbology with the numeric payload "200"
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "200"))
        {
            // Configure the Aztec barcode to use Rune SymbolMode
            generator.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.Rune;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Aztec Rune barcode saved to: {outputPath}");
    }
}