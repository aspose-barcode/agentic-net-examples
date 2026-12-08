// Title: Generate UPC-A barcode with custom XDimension and save as PNG
// Description: This example creates a UPC-A barcode using Aspose.BarCode, sets the XDimension to 2 pixels, and saves the image as a PNG file.
// Category-Description: Demonstrates barcode generation with Aspose.BarCode's BarcodeGenerator class, focusing on setting barcode dimensions and exporting to image formats. Commonly used for creating product barcodes (e.g., UPC-A) in retail applications, where developers need to control module size and output file type. Covers EncodeTypes, BarcodeParameters, and BarCodeImageFormat APIs.
// Prompt: Generate a UPC-A barcode with XDimension 2 pixels and save as PNG.
// Tags: upc-a, barcode, generation, png, xdimension, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a UPC-A barcode, configures its XDimension,
/// and saves the result as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "upca.png");

        // Initialize the barcode generator for UPC-A with a valid 12‑digit value.
        using (var generator = new BarcodeGenerator(EncodeTypes.UPCA, "123456789012"))
        {
            // Configure the XDimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Render and save the barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"UPC‑A barcode saved to: {outputPath}");
    }
}