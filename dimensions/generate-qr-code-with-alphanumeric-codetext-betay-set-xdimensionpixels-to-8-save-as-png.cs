// Title: Generate QR Code with Alphanumeric Text and Custom X-Dimension
// Description: Demonstrates creating a QR code with the alphanumeric text "BETAY", setting the module size to 8 pixels, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.QR. Developers commonly need to customize QR code dimensions, specify code text, and export to common image formats such as PNG. The snippet shows typical steps: instantiate the generator, adjust parameters, and save the result.
// Prompt: Generate a QR code with alphanumeric CodeText "BETAY", set XDimension.Pixels to 8, save as PNG.
// Tags: qr, generation, png, aspose.barcode, barcodegenerator, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR code image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a QR code with text "BETAY", sets module size, and saves as PNG.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "BETAY_QR.png");

        // Initialize the barcode generator for QR code with the specified text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "BETAY"))
        {
            // Set the size of each QR module (pixel dimension) to 8
            generator.Parameters.Barcode.XDimension.Pixels = 8;

            // Save the generated QR code as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"QR code saved to: {outputPath}");
    }
}