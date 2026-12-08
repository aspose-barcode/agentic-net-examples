// Title: Generate ITF‑14 Barcode with Custom Border Thickness and Save as PNG
// Description: This example creates an ITF‑14 barcode, sets the border thickness to 5 pixels, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for the ITF‑14 symbology, focusing on barcode parameter customization such as border thickness. It uses the BarcodeGenerator class and related parameter objects to configure visual properties before saving. Developers working with product packaging, shipping labels, or inventory systems often need to generate ITF‑14 barcodes with specific styling requirements.
// Prompt: Create ITF‑14 barcode, set ITFParameters.BorderThickness.Pixels to 5, and save PNG.
// Tags: itf-14,barcode,generation,border-thickness,output-png,aspose.barcode,aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates an ITF‑14 barcode, applies a custom border thickness,
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "ITF14.png");

        // Create a BarcodeGenerator for the ITF‑14 symbology with the specified data.
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            // Set the border thickness to 5 pixels.
            generator.Parameters.Barcode.ITF.BorderThickness.Pixels = 5f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"ITF‑14 barcode saved to: {outputPath}");
    }
}