// Title: Generate GS1 QR Code with custom XDimension and save as PNG
// Description: Demonstrates creating a GS1 QR Code barcode using Aspose.BarCode, setting the X-dimension to 4 pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension for GS1 QR Code symbology. It shows the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, which are commonly used by developers to create and export barcodes in various formats for labeling, packaging, and inventory applications.
// Prompt: Generate a GS1 QR Code barcode with XDimension.Pixels 4 and CodeText "(01)33333333333339" then save PNG.
// Tags: gs1qr, qrcode, barcode generation, xdimension, png, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 QR Code barcode with a custom X-dimension and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its X-dimension, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1qr.png");

        // Initialize the barcode generator with GS1 QR symbology and the required code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1QR, "(01)33333333333339"))
        {
            // Set the X-dimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"GS1 QR Code saved to: {outputPath}");
    }
}