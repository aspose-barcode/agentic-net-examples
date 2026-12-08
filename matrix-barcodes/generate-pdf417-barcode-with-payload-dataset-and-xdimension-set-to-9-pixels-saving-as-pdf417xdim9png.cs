// Title: Generate PDF417 barcode with custom XDimension
// Description: This example creates a PDF417 barcode containing the text "DataSet", sets the X‑dimension to 9 pixels, and saves the image as a PNG file.
// Category-Description: Demonstrates how to generate 2‑D barcodes using Aspose.BarCode for .NET. The example focuses on configuring barcode parameters such as XDimension for PDF417 symbology and saving the result in PNG format. Developers working with barcode generation, custom sizing, and image export can use this pattern as a reference.
// Prompt: Generate a PDF417 barcode with payload "DataSet" and XDimension set to 9 pixels, saving as Pdf417XDim9.png.
// Tags: pdf417, barcode, generation, png, xdimension, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point that generates a PDF417 barcode with a specific XDimension and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the barcode, configures its XDimension, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Pdf417XDim9.png");

        // Create a BarcodeGenerator for PDF417 symbology with the payload "DataSet".
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "DataSet"))
        {
            // Set the XDimension (module width) to 9 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 9f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}