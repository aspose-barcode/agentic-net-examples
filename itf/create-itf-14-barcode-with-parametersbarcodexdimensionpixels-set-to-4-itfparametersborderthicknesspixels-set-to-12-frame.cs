// Title: Create ITF‑14 barcode with custom dimensions and border
// Description: Demonstrates how to generate an ITF‑14 barcode, set the X‑dimension to 4 pixels, configure a 12‑pixel border, apply a bar‑style frame, and save the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and ITF‑14 specific parameters such as XDimension, BorderThickness, and BorderType. Typical use cases include creating packaging barcodes with precise sizing and visual framing. Developers often need to customize dimensions and borders to meet labeling standards, and this snippet shows the essential API calls.
// Prompt: Create ITF‑14 barcode with Parameters.Barcode.XDimension.Pixels set to 4, ITFParameters.BorderThickness.Pixels set to 12, frame style ITF14BorderType.Bar, and save PNG.
// Tags: itf14, barcode, generation, xdimension, border, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates an ITF‑14 barcode with specific X‑dimension,
/// border thickness, and border style, then saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF14_Bar.png");

        // Create a BarcodeGenerator for the ITF‑14 symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            // Set the X‑dimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Configure the border thickness to 12 pixels.
            generator.Parameters.Barcode.ITF.BorderThickness.Pixels = 12;

            // Choose the bar‑style frame for the ITF‑14 barcode.
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.Bar;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}