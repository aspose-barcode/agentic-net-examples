// Title: Generate GS1 QR Code and Save as PNG
// Description: Demonstrates creating a GS1 QR Code barcode with a specific code text and X-dimension, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.GS1QR. It shows setting barcode parameters such as XDimension and exporting the result to common image formats. Developers working with GS1 QR symbology for product identification or data encoding can use this pattern to integrate barcode creation into .NET applications.
// Prompt: Create a GS1 QR Code barcode with CodeText "(01)77777777777771" XDimension.Pixels 9 and save PNG.
// Tags: gs1qr, qr code, barcode generation, png, aspose.barcode, xdimension, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 QR Code barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its dimensions, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1qr.png");

        // Initialize the barcode generator with GS1 QR symbology and the required code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1QR, "(01)77777777777771"))
        {
            // Set the X-dimension (module size) to 9 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 9f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the PNG file has been saved.
        Console.WriteLine($"GS1 QR Code saved to: {outputPath}");
    }
}