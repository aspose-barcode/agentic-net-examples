// Title: Generate Postnet Barcode with Custom Bar Heights and Save as PNG
// Description: Demonstrates creating a Postnet barcode, customizing short and full bar heights, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes to produce postal barcodes. Developers often need to adjust bar dimensions (XDimension, BarHeight, ShortBarHeight) for compliance with mailing standards and then export the barcode to common image formats such as PNG. The snippet highlights typical steps: initializing the generator, configuring parameters, and saving the output.
// Prompt: Create a Postnet barcode, set Postal.ShortBarHeight.Pixels to 25, and output PNG image. Set the full BarHeight to 100 pixels.
// Tags: postnet, barcode generation, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Postnet barcode with custom bar heights and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);

        // Define the full path for the resulting PNG image.
        string outputPath = Path.Combine(outputDir, "PostnetBarcode.png");

        // Initialize the barcode generator for the Postnet symbology with sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Postnet, "123456"))
        {
            // Set the X-dimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Set the full bar height to 100 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 100;

            // Set the short bar height (used for postal barcodes) to 25 pixels.
            generator.Parameters.Barcode.Postal.ShortBarHeight.Pixels = 25;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}