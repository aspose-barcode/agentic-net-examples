// Title: Generate QR Code with Alphanumeric Text and Custom XDimension
// Description: Demonstrates creating a QR code containing the alphanumeric string "QRALPHA123", configuring the module size via XDimension.Pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.QR to produce QR codes. It shows setting barcode parameters such as XDimension for module size, a common requirement when customizing barcode appearance for printing or screen display. Developers often need to generate QR codes programmatically, adjust dimensions, and export them to image formats like PNG.
// Prompt: Generate a QR code with alphanumeric CodeText "QRALPHA123", set XDimension.Pixels to 3, save as PNG.
// Tags: qr code, alphanumeric, xdimension, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR code with alphanumeric text, custom XDimension, and saving as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the QR code and writes the output path to console.
    /// </summary>
    static void Main(string[] args)
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_alphanumeric.png");

        // Initialize the barcode generator for QR encoding with the specified alphanumeric text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "QRALPHA123"))
        {
            // Set the module size (XDimension) to 3 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the generated QR code as a PNG image to the output path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved QR code image
        Console.WriteLine($"QR code saved to {outputPath}");
    }
}