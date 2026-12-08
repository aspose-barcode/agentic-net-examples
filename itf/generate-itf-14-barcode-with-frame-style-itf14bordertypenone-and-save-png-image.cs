// Title: Generate ITF-14 barcode without border and save as PNG
// Description: Demonstrates creating an ITF‑14 barcode with no frame using Aspose.BarCode, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as X‑dimension and border style. It uses the BarcodeGenerator class with EncodeTypes.ITF14 and the ITF14BorderType enumeration. Developers often need to produce ITF‑14 barcodes for packaging and logistics, customizing appearance before exporting to common image formats like PNG.
// Prompt: Generate ITF‑14 barcode with frame style ITF14BorderType.None and save PNG image.
// Tags: itf14, barcode, generation, border, none, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ITF‑14 barcode without a border and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF14_None.png");

        // Create a BarcodeGenerator for the ITF‑14 symbology with the specified data.
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            // Set the X‑dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Remove the default border by setting the border type to None.
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.None;

            // Save the generated barcode image as a PNG file at the defined path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}