// Title: Generate QR Code with Alphanumeric Text and Custom X-Dimension
// Description: Demonstrates creating a QR code containing the alphanumeric string "ALPHAX", configuring the module size via XDimension.Pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.QR to produce QR codes. It shows setting barcode parameters such as XDimension for module size, a common requirement when customizing barcode appearance for printing or display. Developers working with barcode creation, especially QR codes, often need to adjust dimensions and export images in various formats.
// Prompt: Generate a QR code with alphanumeric CodeText "ALPHAX", set XDimension.Pixels to 7, save as PNG.
// Tags: qr, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR code with custom X-dimension and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the QR code and writes the output path to console.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_alphax.png");

        // Create a BarcodeGenerator for QR encoding with the specified alphanumeric text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "ALPHAX"))
        {
            // Set the size of each QR module (pixel dimension) to 7
            generator.Parameters.Barcode.XDimension.Pixels = 7f;

            // Save the generated QR code as a PNG image to the output path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved QR code image
        Console.WriteLine($"QR code saved to: {outputPath}");
    }
}