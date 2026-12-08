// Title: Generate Postnet Barcode and Save as PNG
// Description: Demonstrates creating a Postnet barcode from numeric data and saving it as a PNG image file.
// Category-Description: Shows how to use Aspose.BarCode to generate postal barcodes. The example uses BarcodeGenerator with EncodeTypes.Postnet, configures dimensions via Parameters.Barcode, and saves the result with BarCodeImageFormat. This pattern is common for developers needing to create printable barcode images for mailing applications.
// Prompt: Create a Postnet barcode with numeric data "12345" and save as PNG.
// Tags: postnet, barcode, generation, png, aspose.barcode, aspose.barcode.generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Postnet barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Postnet.png");

        // Create a BarcodeGenerator for the Postnet symbology with the data "12345".
        using (var generator = new BarcodeGenerator(EncodeTypes.Postnet, "12345"))
        {
            // Set the X-dimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Set the overall bar height to 50 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 50;

            // Set the short bar height (used in Postnet) to 20 pixels.
            generator.Parameters.Barcode.Postal.ShortBarHeight.Pixels = 20;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Postnet barcode saved to: {outputPath}");
    }
}