// Title: Create PDF417 barcode and save as PNG
// Description: Demonstrates generating a PDF417 barcode with the text "HelloWorld", setting its X-dimension to 2 pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Pdf417. Typical use cases include creating PDF417 barcodes for inventory, shipping, or identification purposes, where developers need to customize size parameters and export the barcode to common image formats such as PNG.
// Prompt: Create a basic PDF417 barcode with text "HelloWorld", set XDimension to 2 pixels, and save as PNG.
// Tags: pdf417, barcode, generation, xdimension, png, aspose.barcode, image-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a PDF417 barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the barcode and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HelloWorldPdf417.png");

        // Initialize the barcode generator with PDF417 symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "HelloWorld"))
        {
            // Set the X‑dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}