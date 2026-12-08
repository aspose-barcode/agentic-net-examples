// Title: Generate Aztec FullRange Barcode with Custom Aspect Ratio and Error Level
// Description: Creates an Aztec barcode using FullRange symbol mode, sets an aspect ratio of 0.9 and a 45% error correction level, then saves it as a PNG file.
// Category-Description: This example demonstrates basic barcode generation with Aspose.BarCode for .NET, focusing on Aztec symbology configuration. It shows how to adjust Aztec-specific parameters such as AspectRatio, ErrorLevel, and SymbolMode using the BarcodeGenerator class. Developers working on QR code, Aztec, or other 2‑D barcode generation can use similar patterns to customize encoding options before exporting images.
// Prompt: Generate Aztec barcode FullRange with AspectRatio 0.9, ErrorLevel 45 percent, and save PNG.
// Tags: aztec,barcode,generation,aspectratio,errorlevel,fullrange,png,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate an Aztec barcode with specific parameters
/// and save it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Configures the Aztec barcode generator,
    /// applies custom settings, and writes the resulting image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AztecFullRange.png");

        // Initialize the barcode generator for Aztec symbology with sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "Sample Text"))
        {
            // Configure Aztec-specific parameters:

            // Set the aspect ratio to 0.9 (width/height).
            generator.Parameters.Barcode.Aztec.AspectRatio = 0.9f;

            // Set the error correction level to 45 percent.
            generator.Parameters.Barcode.Aztec.ErrorLevel = 45;

            // Use FullRange symbol mode to allow the full character set.
            generator.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.FullRange;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}