// Title: Generate Aztec barcode with custom aspect ratio and save as PNG
// Description: This example creates an Aztec barcode with an aspect ratio of 0.5 using Aspose.BarCode and writes the image to a PNG file.
// Category-Description: Demonstrates barcode generation using Aspose.BarCode's BarcodeGenerator for Aztec symbology. It covers setting barcode parameters such as AspectRatio, selecting the EncodeTypes, and exporting the result in common image formats. Developers use these patterns to integrate barcode creation into .NET applications for labeling, tracking, and data encoding scenarios.
// Prompt: Generate Aztec barcode with AspectRatio 0.5, default SymbolMode, and export the PNG output.
// Tags: aztec, barcode, generation, aspectratio, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Aztec barcode with a specific aspect ratio and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that configures the barcode generator, sets the aspect ratio, saves the image, and outputs the file location.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AztecAspectRatio0.5.png");

        // Initialize the barcode generator for Aztec symbology with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "SampleText"))
        {
            // Set the aspect ratio of the Aztec barcode to 0.5 (default SymbolMode is used).
            generator.Parameters.Barcode.Aztec.AspectRatio = 0.5f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}