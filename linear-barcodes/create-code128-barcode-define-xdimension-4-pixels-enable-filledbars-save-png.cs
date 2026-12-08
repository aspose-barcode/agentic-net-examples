// Title: Generate Code128 barcode with custom XDimension and filled bars, saved as PNG
// Description: Demonstrates creating a Code128 barcode, setting the X‑dimension to 4 pixels, enabling filled bars, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode appearance using the BarcodeGenerator class. Typical use cases include customizing bar width (XDimension) and bar fill style for high‑resolution printing or screen display. Developers often need to adjust these parameters when integrating barcode creation into reporting, inventory, or labeling solutions.
// Prompt: Create a Code128 barcode, define XDimension 4 pixels, enable FilledBars, save PNG.
// Tags: code128, xdimension, filledbars, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with specific visual settings
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Creates a barcode, configures XDimension and FilledBars, then writes the PNG file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code128_FilledBars.png");

        // Initialize the barcode generator with Code128 symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Set the XDimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Enable filled bars to produce solid black bars without gaps.
            generator.Parameters.Barcode.FilledBars = true;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}