// Title: Generate Compact Aztec Barcode with Custom Layers and Aspect Ratio and Save as PNG
// Description: This example creates a compact Aztec barcode, configures its layers count and aspect ratio, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for the Aztec symbology. Shows how to use BarcodeGenerator, set Aztec-specific parameters such as SymbolMode, LayersCount, and AspectRatio, and export the barcode to a PNG file. Useful for developers needing to embed compact Aztec codes in documents, labels, or mobile applications.
// Prompt: Create Aztec barcode Compact, set LayersCount 2, AspectRatio 0.8, and export PNG.
// Tags: aztec,barcode,generation,compact,layerscount,aspectratio,png,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a compact Aztec barcode with custom settings and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the output folder, configures the barcode generator,
    /// sets Aztec-specific parameters, saves the image, and writes the result path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file.
        string outputPath = Path.Combine(outputDir, "AztecCompact.png");

        // Initialize the barcode generator for Aztec symbology with sample text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "Sample"))
        {
            // Set the Aztec symbol mode to Compact.
            generator.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.Compact;

            // Configure the number of layers in the Aztec code.
            generator.Parameters.Barcode.Aztec.LayersCount = 2;

            // Adjust the aspect ratio of the barcode.
            generator.Parameters.Barcode.Aztec.AspectRatio = 0.8f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}