// Title: Generate a Postnet barcode with custom bar height and save as PNG
// Description: Demonstrates how to create a Postnet barcode, set its bar height to 80 pixels, and save the image as a PNG file using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical use cases include generating postal barcodes for mailing applications, customizing visual properties such as bar height, and exporting to common image formats. Developers often need quick code snippets to integrate barcode creation into .NET services or desktop utilities.
// Prompt: Generate a Postnet barcode with BarHeight.Pixels equal to 80 pixels and store as PNG.
// Tags: postnet, barcode generation, png, barheight, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Postnet barcode, sets a custom bar height,
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes the file path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "PostnetBarcode.png");

        // Initialize the barcode generator with Postnet symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.Postnet, "123456"))
        {
            // Set the bar height to 80 pixels (float value required by the API).
            generator.Parameters.Barcode.BarHeight.Pixels = 80f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}