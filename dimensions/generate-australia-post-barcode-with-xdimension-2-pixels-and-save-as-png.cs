// Title: Generate Australia Post Barcode with Custom XDimension
// Description: Creates an Australia Post barcode using Aspose.BarCode, sets the X-dimension to 2 pixels, and saves the image as a PNG file.
// Category-Description: This example demonstrates barcode generation with Aspose.BarCode, focusing on the BarcodeGenerator class and EncodeTypes enumeration. It shows how to configure barcode parameters such as XDimension and export the result in a common image format. Developers working on shipping, logistics, or document automation often need to create Australia Post barcodes for labeling and tracking purposes.
// Prompt: Generate an Australia Post barcode with XDimension 2 pixels and save as PNG.
// Tags: barcode, australia post, xdimension, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate an Australia Post barcode,
/// customize its X-dimension, and save it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AustraliaPost.png");

        // Initialize the barcode generator for Australia Post symbology with a valid code text.
        // The code "1101234567" consists of the FCC (11) followed by an 8‑digit sorting code.
        using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, "1101234567"))
        {
            // Configure the X-dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode image as a PNG file at the specified location.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Australia Post barcode saved to: {outputPath}");
    }
}