// Title: Generate DataBar Expanded barcode and save as PNG
// Description: Demonstrates creating a DataBar Expanded barcode with a specific code text, setting the X-dimension in pixels, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes to produce barcodes. It covers typical tasks such as configuring barcode parameters (e.g., XDimension), selecting image formats, and saving the result. Developers working on inventory, shipping, or retail solutions often need to generate DataBar Expanded symbols for GS1-128 data.
// Prompt: Generate DataBar Expanded barcode with CodeText "(01)65465465465462(21)SN654" and XDimension.Pixels 2, then save PNG.
// Tags: databar expanded, barcode generation, png output, aspose.barcode, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DataBar Expanded barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates the barcode, configures its X-dimension, saves the image, and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command-line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataBarExpanded.png");

        // Initialize the barcode generator with the desired symbology and code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarExpanded, "(01)65465465465462(21)SN654"))
        {
            // Set the X-dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode image in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}