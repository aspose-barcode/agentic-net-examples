// Title: Generate Patch T barcode as PNG with hidden code text
// Description: Creates a Patch Code (Patch T) barcode, hides the human‑readable text, and saves it as a PNG file.
// Category-Description: This example demonstrates basic barcode generation using Aspose.BarCode. It showcases the BarcodeGenerator class with EncodeTypes.PatchCode, configuring CodeTextParameters to suppress visible text, and saving the result in PNG format. Developers working with barcode creation, image export, or custom barcode appearance will find similar patterns across the Aspose.BarCode documentation and sample collection.
// Prompt: Generate Patch T barcode as separate PNG image with hidden code text and default settings, then save.
// Tags: patchcode, barcode generation, png, hidden code text, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Patch T barcode, hide its code text, and save it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output directory, generates the barcode, and writes the file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output folder relative to the current working directory and ensure it exists.
        string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputFolder);

        // Build the full path for the PNG file that will contain the barcode.
        string outputPath = Path.Combine(outputFolder, "PatchT.png");

        // Initialize the barcode generator for Patch Code (Patch T) with the desired code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch T"))
        {
            // Hide the human‑readable code text so only the barcode graphic is saved.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the generated barcode as a PNG image using default settings.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Patch T barcode saved to: {outputPath}");
    }
}