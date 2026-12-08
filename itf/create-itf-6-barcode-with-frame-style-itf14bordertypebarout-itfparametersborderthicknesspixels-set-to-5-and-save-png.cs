// Title: Create ITF‑6 barcode with outer border and custom thickness
// Description: Demonstrates generating an ITF‑6 barcode, applying an outer border style with a thickness of 5 pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.ITF6. It covers configuring ITF-specific parameters such as BorderType and BorderThickness, which are common tasks when customizing barcode appearance for packaging, inventory, or labeling solutions. Developers often need to adjust border styles and export the barcode to image formats like PNG for integration into reports or UI.
// Prompt: Create ITF‑6 barcode with frame style ITF14BorderType.BarOut, ITFParameters.BorderThickness.Pixels set to 5, and save PNG.
// Tags: itf6, barcode, border, png, aspose.barcode, generation, encode, itf14bordertype, itfparameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates an ITF‑6 barcode with an outer border, sets a custom border thickness,
/// and saves the barcode image as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its appearance,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "ITF6BarOut.png");

        // Initialize the barcode generator for ITF‑6 symbology with the data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF6, "123456"))
        {
            // Apply an outer border style specific to ITF‑14 barcodes.
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.BarOut;

            // Set the border thickness to 5 pixels.
            generator.Parameters.Barcode.ITF.BorderThickness.Pixels = 5f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}