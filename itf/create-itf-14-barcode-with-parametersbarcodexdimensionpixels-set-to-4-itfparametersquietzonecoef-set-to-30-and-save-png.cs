// Title: Generate ITF‑14 Barcode with Custom XDimension and Quiet Zone
// Description: Demonstrates creating an ITF‑14 barcode, setting the X‑dimension to 4 pixels and the quiet‑zone coefficient to 30, then saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.ITF14. It covers typical scenarios such as product packaging and inventory labeling where developers need to customize barcode dimensions and quiet zones before exporting to common image formats like PNG.
// Prompt: Create ITF‑14 barcode with Parameters.Barcode.XDimension.Pixels set to 4, ITFParameters.QuietZoneCoef set to 30, and save PNG.
// Tags: itf-14, barcode, generation, png, xdimension, quietzone, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ITF‑14 barcode with custom dimension settings and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "ITF14.png");

        // Initialize the barcode generator for ITF‑14 symbology with the provided data string.
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            // Set the X‑dimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Adjust the quiet‑zone coefficient to 30 (affects the margin around the barcode).
            generator.Parameters.Barcode.ITF.QuietZoneCoef = 30;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}