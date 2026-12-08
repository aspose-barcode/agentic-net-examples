// Title: Generate ITF‑14 Barcode with Custom XDimension and Border Thickness
// Description: Demonstrates creating an ITF‑14 barcode, setting the X‑dimension to 2 pixels and the border thickness to 5 pixels, then saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.ITF14. It shows how to configure barcode parameters such as XDimension and ITF border thickness, which are common requirements for product packaging and inventory labeling. Developers often need to customize these settings to meet printing specifications and regulatory standards.
// Prompt: Create ITF‑14 barcode with Parameters.Barcode.XDimension.Pixels set to 2, ITFParameters.BorderThickness.Pixels set to 5, and save PNG.
// Tags: itf14, barcode, generation, png, xdimension, border, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ITF‑14 barcode with custom dimensions and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode, applies custom settings, and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF14.png");

        // Create a BarcodeGenerator for the ITF‑14 symbology with the specified data string.
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            // Set the X‑dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Set the border thickness of the ITF‑14 barcode to 5 pixels.
            generator.Parameters.Barcode.ITF.BorderThickness.Pixels = 5f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}