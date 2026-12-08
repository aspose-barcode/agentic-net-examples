// Title: Generate EAN13 Barcode with Point Font Units and Save as PNG
// Description: Demonstrates how to create an EAN‑13 barcode, set the human‑readable text font size using point units, and save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and CodeTextParameters to customize barcode appearance. Typical use cases include creating product barcodes for retail, setting precise font measurements, and exporting to common image formats. Developers often need to adjust X‑dimension, font units, and output format when integrating barcode creation into .NET applications.
// Prompt: Use Unit.Point for FontUnit of human‑readable text, then generate EAN13 barcode saved as PNG.
// Tags: ean13, barcode, generation, png, fontunit, point, aspose.barcode, c#
using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an EAN‑13 barcode, configures font units in points,
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ean13.png");

        // Create a BarcodeGenerator for the EAN‑13 symbology with the specified data.
        using (var generator = new BarcodeGenerator(EncodeTypes.EAN13, "1234567890128"))
        {
            // Set the module (X‑dimension) size in points.
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Configure the human‑readable text: set font size in points and position it below the barcode.
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"EAN13 barcode saved to {outputPath}");
    }
}