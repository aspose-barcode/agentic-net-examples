// Title: Create ITF‑14 barcode with outer frame and save as PNG
// Description: Demonstrates generating an ITF‑14 barcode with the BarOut frame style using Aspose.BarCode and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on symbology configuration and image output. It showcases the use of BarcodeGenerator, EncodeTypes, and ITF14BorderType to customize barcode appearance, a common task for developers needing to produce printable barcodes for packaging and logistics.
// Prompt: Create ITF‑14 barcode with frame style ITF14BorderType.BarOut, default XDimension, and save PNG.
// Tags: itf14, barcode, generation, png, aspnet, aspose.barcode, frame, bordertype

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating an ITF‑14 barcode with an outer border and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF14_BarOut.png");

        // Initialize the barcode generator with ITF‑14 symbology and the data to encode
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            // Apply the BarOut border type to draw an outer frame around the barcode
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.BarOut;

            // Save the generated barcode image as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}