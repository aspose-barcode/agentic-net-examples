// Title: Generate ITF-14 barcode with frame border and save as PNG
// Description: This example creates an ITF‑14 barcode with a frame border style and saves it as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with EncodeTypes.ITF14. Typical for product packaging where ITF‑14 codes are required, showing how to configure dimensions and border styles. Developers often need to customize appearance and export formats for integration into inventory or labeling systems.
// Prompt: Generate ITF‑14 barcode with frame style ITF14BorderType.Frame and save PNG image.
// Tags: itf14, barcode, generation, png, frame, border, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates an ITF‑14 barcode with a frame border and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its appearance, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF14_Frame.png");

        // Initialize the barcode generator with ITF‑14 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Apply a frame border around the barcode.
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.Frame;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"ITF‑14 barcode saved to: {outputPath}");
    }
}