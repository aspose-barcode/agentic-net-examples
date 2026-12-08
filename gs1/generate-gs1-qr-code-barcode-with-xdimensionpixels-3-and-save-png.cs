// Title: Generate GS1 QR Code with custom XDimension and save as PNG
// Description: Demonstrates creating a GS1 QR Code barcode using Aspose.BarCode, setting the X-dimension to 3 pixels, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension for GS1 QR Code symbology. It shows usage of the BarcodeGenerator class, EncodeTypes enumeration, and BarCodeImageFormat for output. Developers often need to generate GS1 QR Codes for product identification and require control over module size for scanning reliability.
// Prompt: Generate a GS1 QR Code barcode with XDimension.Pixels 3 and save PNG.
// Tags: gs1qr, qrcode, barcode, generation, xdimension, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 QR Code barcode with a custom X-dimension and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its X-dimension, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1QR.png");

        // Initialize the barcode generator for GS1 QR Code with sample data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1QR, "(01)12345678901231(21)ASPOSE(30)9876"))
        {
            // Set the X-dimension (module size) to 3 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 3;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the PNG file was saved
        Console.WriteLine($"GS1 QR Code saved to: {outputPath}");
    }
}