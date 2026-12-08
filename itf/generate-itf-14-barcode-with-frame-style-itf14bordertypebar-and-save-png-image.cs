// Title: Generate ITF-14 Barcode with Bar Frame and Save as PNG
// Description: This example creates an ITF‑14 barcode with a bar‑style frame and saves it as a PNG image.
// Category-Description: Demonstrates how to use Aspose.BarCode.Generation to produce ITF‑14 barcodes, a common symbology for packaging and logistics. The example showcases the BarcodeGenerator class, EncodeTypes enumeration, and barcode parameter settings such as X‑dimension and ITF‑14 border style. Developers working with product labeling, inventory tracking, or shipping often need to generate ITF‑14 barcodes programmatically and customize their appearance before exporting to image formats.
// Prompt: Generate ITF‑14 barcode with frame style ITF14BorderType.Bar and save PNG image.
// Tags: itf14, barcode, generation, png, aspose.barcode, frame, border

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ITF‑14 barcode with a bar‑style frame
/// and saves the result as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF14_Bar.png");

        // Create a BarcodeGenerator for the ITF‑14 symbology with the specified data.
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            // Set the X‑dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Apply a bar‑style frame around the ITF‑14 barcode.
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.Bar;

            // Save the generated barcode as a PNG image to the defined path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"ITF‑14 barcode saved to: {outputPath}");
    }
}