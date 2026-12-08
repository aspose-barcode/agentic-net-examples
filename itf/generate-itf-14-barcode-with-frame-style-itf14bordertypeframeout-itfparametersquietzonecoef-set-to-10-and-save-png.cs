// Title: Generate ITF‑14 barcode with FrameOut border and custom quiet zone
// Description: This example creates an ITF‑14 barcode, applies a FrameOut border style, sets the quiet zone coefficient to 10, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode generation for the ITF‑14 symbology, covering key classes such as BarcodeGenerator, EncodeTypes, and ITF parameters. Typical use cases include product packaging and logistics where ITF‑14 barcodes are required. Developers often need to customize border styles and quiet zones to meet labeling standards.
// Prompt: Generate ITF‑14 barcode with frame style ITF14BorderType.FrameOut, ITFParameters.QuietZoneCoef set to 10, and save PNG.
// Tags: itf14, barcode, generation, png, frameout, quietzone, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ITF‑14 barcode with a FrameOut border
/// and a custom quiet zone coefficient, then saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF14_FrameOut.png");

        // Initialize the barcode generator with ITF‑14 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            // Set the border style to FrameOut (border drawn outside the barcode).
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.FrameOut;

            // Increase the quiet zone (margin) by setting the coefficient to 10.
            generator.Parameters.Barcode.ITF.QuietZoneCoef = 10;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}