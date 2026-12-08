// Title: Generate EAN13 Barcode and Save as PNG
// Description: Demonstrates creating an EAN13 barcode with a 12‑digit value and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes to produce barcodes. Typical use cases include generating product barcodes, inventory tags, or any EAN13‑compliant identifiers for retail. Developers often need to configure barcode dimensions and export the result to common image formats such as PNG.
// Prompt: Create an EAN13 barcode with 12-digit data "123456789012" and save as PNG.
// Tags: ean13, barcode, generation, png, aspose.barcode, encode, image

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an EAN13 barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures its appearance, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ean13.png");

        // Initialize the barcode generator with the EAN13 symbology and the required 12‑digit data.
        using (var generator = new BarcodeGenerator(EncodeTypes.EAN13, "123456789012"))
        {
            // Set the X‑dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image to the console.
        Console.WriteLine($"EAN13 barcode saved to: {outputPath}");
    }
}