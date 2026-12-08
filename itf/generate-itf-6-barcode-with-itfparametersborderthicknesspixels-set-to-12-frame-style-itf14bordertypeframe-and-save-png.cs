// Title: Generate ITF‑6 barcode with custom border thickness and frame style
// Description: Demonstrates how to create an ITF‑6 barcode, set a 12‑pixel border, apply a frame border style, and save the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and ITF-specific parameters. Typical scenarios include packaging, inventory, and logistics where ITF‑6 barcodes are required. Developers often need to customize visual aspects such as border thickness and style before exporting the barcode to common image formats.
// Prompt: Generate ITF‑6 barcode with ITFParameters.BorderThickness.Pixels set to 12, frame style ITF14BorderType.Frame, and save PNG.
// Tags: itf6, barcode, border, frame, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an ITF‑6 barcode with a custom border and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF6BorderFrame.png");

        // Initialize the barcode generator for ITF‑6 symbology with the data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF6, "123456"))
        {
            // Set the border thickness to 12 pixels.
            generator.Parameters.Barcode.ITF.BorderThickness.Pixels = 12;

            // Apply a frame style to the border.
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.Frame;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}