// Title: Generate Aztec Barcode with Auto SymbolMode and 60% Error Correction, Export as PNG
// Description: This example creates an Aztec barcode using the Auto symbol mode and sets the error correction level to 60 percent, then saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for Aztec symbology. Shows how to configure SymbolMode, ErrorLevel, and XDimension via the BarcodeGenerator and Parameters classes, a common task when creating high‑density 2‑D barcodes for mobile or document scanning applications. Useful for developers needing to produce Aztec codes with specific error correction and export formats.
// Prompt: Generate Aztec barcode Auto SymbolMode with ErrorLevel 60 percent and export PNG.
// Tags: aztec, barcode, generation, errorlevel, symbolmode, png, aspose.barcode, 2d, symbology

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Aztec barcode with auto symbol mode,
/// a 60% error correction level, and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its parameters,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AztecAutoError60.png");

        // Initialize the barcode generator for Aztec symbology with sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Aztec, "Sample Aztec Barcode"))
        {
            // Set the Aztec symbol mode to Auto, allowing the library to choose the optimal size.
            generator.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.Auto;

            // Configure the error correction level to 60 percent.
            generator.Parameters.Barcode.Aztec.ErrorLevel = 60;

            // Define the X-dimension (module size) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}