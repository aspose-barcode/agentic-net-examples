// Title: Generate Code128 Barcode with Custom X-Dimension and Save as PNG
// Description: Demonstrates how to set the X-dimension of a Code128 barcode to 8 pixels, generate the barcode image, and save it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and Parameters.Barcode to customize barcode appearance. Typical use cases include creating high‑resolution barcodes for printing or digital display where precise module sizing is required. Developers often need to adjust X‑dimension, symbology, and output format to meet scanning standards and branding guidelines.
// Prompt: Set Parameters.Barcode.XDimension.Pixels to 8, generate the barcode, and save as PNG.
// Tags: barcode symbology, generation, png, xdimension, aspose.barcode, code128

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with a custom X‑dimension and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a BarcodeGenerator, configures the X‑dimension, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the data to encode.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the X-dimension (module width) to 8 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 8f;

            // Generate the barcode image and save it as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}