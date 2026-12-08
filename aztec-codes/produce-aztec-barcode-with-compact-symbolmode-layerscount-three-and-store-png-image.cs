// Title: Generate Compact Aztec Barcode and Save as PNG
// Description: This example creates an Aztec barcode using the Compact symbol mode with three layers and saves it as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with EncodeTypes.Aztec. Shows how to configure Aztec-specific parameters such as SymbolMode and LayersCount, then export the result to a PNG image. Useful for developers needing to embed compact Aztec symbols in documents, tickets, or mobile apps.
// Prompt: Produce an Aztec barcode with Compact SymbolMode, LayersCount three, and store the PNG image.
// Tags: aztec, barcode, generation, png, compact, layers, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a compact Aztec barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures its parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AztecCompact.png");

        // Initialize the barcode generator for Aztec symbology with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "Sample"))
        {
            // Set the Aztec symbol mode to Compact, which reduces the overall size of the barcode.
            generator.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.Compact;

            // Specify the number of layers (error correction and data capacity) for the barcode.
            generator.Parameters.Barcode.Aztec.LayersCount = 3;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Aztec barcode saved to {outputPath}");
    }
}