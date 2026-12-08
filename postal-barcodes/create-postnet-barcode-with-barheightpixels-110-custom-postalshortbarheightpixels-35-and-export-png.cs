// Title: Generate Postnet Barcode and Save as PNG
// Description: Demonstrates creating a Postnet barcode with specific bar heights and exporting it to a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.Postnet to produce postal barcodes. It covers setting barcode dimensions, customizing postal-specific parameters, and saving the result in a common image format. Developers working with mailing systems, logistics, or any application that requires printable postal barcodes will find these patterns useful.
// Prompt: Create a Postnet barcode with BarHeight.Pixels 110, custom Postal.ShortBarHeight.Pixels 35, and export PNG.
// Tags: postnet, barcode, generation, png, aspose.barcode, image-export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Postnet barcode with custom dimensions and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "PostnetBarcode.png");

        // Initialize the barcode generator for Postnet symbology with the data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.Postnet, "123456"))
        {
            // Set the overall bar height to 110 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 110f;

            // Set the short bar height (specific to postal barcodes) to 35 pixels.
            generator.Parameters.Barcode.Postal.ShortBarHeight.Pixels = 35f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Postnet barcode saved to: {outputPath}");
    }
}