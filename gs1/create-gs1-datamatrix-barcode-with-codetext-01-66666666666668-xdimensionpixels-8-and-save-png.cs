// Title: Generate GS1 DataMatrix barcode and save as PNG
// Description: Demonstrates creating a GS1 DataMatrix barcode with a specific code text and X‑dimension, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.GS1DataMatrix. Typical use cases include encoding product identifiers for supply‑chain labeling and creating machine‑readable graphics. Developers often need to configure barcode parameters such as XDimension and export the result to common image formats like PNG.
// Prompt: Create a GS1 DataMatrix barcode with CodeText "(01)66666666666668" XDimension.Pixels 8 and save PNG.
// Tags: gs1, datamatrix, barcode, generation, png, aspose.barcode, encode types, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 DataMatrix barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1_datamatrix.png");

        // Create a BarcodeGenerator for GS1 DataMatrix with the specified code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, "(01)66666666666668"))
        {
            // Set the X-dimension (module size) to 8 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 8;

            // Save the generated barcode image to the defined path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}