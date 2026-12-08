// Title: Generate ITF‑6 barcode with custom dimensions and frame style
// Description: Demonstrates creating an ITF‑6 barcode, setting X‑dimension to 5 px, quiet zone coefficient to 20, applying a FrameOut border, and saving as PNG.
// Category-Description: Shows how to use Aspose.BarCode Generation API to customize barcode appearance. Covers BarcodeGenerator, EncodeTypes, Parameters.Barcode.XDimension, ITF parameters, and image export. Useful for developers needing precise control over barcode size, quiet zone, and framing for packaging or inventory systems.
// Prompt: Generate ITF‑6 barcode with Parameters.Barcode.XDimension.Pixels set to 5, ITFParameters.QuietZoneCoef set to 20, frame style ITF14BorderType.FrameOut, and save PNG.
// Tags: itf6, barcode, generation, xdimension, quietzone, frameout, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ITF‑6 barcode with specific visual parameters
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, configures the barcode,
    /// saves the image, and writes the result path to the console.
    /// </summary>
    static void Main()
    {
        // Define and create the output folder relative to the current directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full file path for the generated PNG image.
        string outputPath = Path.Combine(outputDir, "ITF6_FrameOut.png");

        // Initialize the barcode generator for ITF‑6 symbology with the data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF6, "123456"))
        {
            // Set the X‑dimension (module width) to 5 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 5;

            // Apply a FrameOut border style specific to ITF barcodes.
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.FrameOut;

            // Increase the quiet zone (margin) coefficient to 20.
            generator.Parameters.Barcode.ITF.QuietZoneCoef = 20;

            // Save the configured barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}