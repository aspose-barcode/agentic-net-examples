// Title: Generate ITF‑14 barcode with custom X‑dimension, quiet zone, and frame border
// Description: This example creates an ITF‑14 barcode, configures the X‑dimension to 2 pixels, sets a quiet‑zone coefficient of 10, applies a frame border style, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation with advanced parameter customization. It covers the use of BarcodeGenerator, EncodeTypes, and ITF‑14 specific settings such as XDimension, QuietZoneCoef, and BorderType. Ideal for developers needing precise control over barcode appearance for packaging or inventory systems.
// Prompt: Generate ITF‑14 barcode with Parameters.Barcode.XDimension.Pixels set to 2, ITFParameters.QuietZoneCoef set to 10, frame style ITF14BorderType.Frame, and save PNG.
// Tags: itf14, barcode, generation, xdimension, quietzone, frameborder, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ITF‑14 barcode with custom dimensions and a frame border, then saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF14_Frame.png");

        // Initialize the barcode generator for ITF‑14 symbology with the sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            // Set the X‑dimension to 2 pixels for higher resolution.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Apply a frame border around the barcode.
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.Frame;

            // Define the quiet‑zone coefficient (10 times the X‑dimension).
            generator.Parameters.Barcode.ITF.QuietZoneCoef = 10;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}