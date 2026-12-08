// Title: Generate QR Code with Alphanumeric Text and Custom X-Dimension
// Description: Demonstrates creating a QR code with the alphanumeric text "CODE2026", setting the module size to 4 pixels, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.QR. Developers commonly need to customize QR code dimensions, specify text, and export to common image formats such as PNG for web or print use.
// Prompt: Generate a QR code with alphanumeric CodeText "CODE2026", set XDimension.Pixels to 4, save as PNG.
// Tags: qr, alphanumeric, barcode generation, png, aspose.barcode, barcodelibrary, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Entry point for the QR code generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a QR code with specified text, custom X-dimension, and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Determine the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_code.png");

        // Initialize the barcode generator for QR encoding with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "CODE2026"))
        {
            // Set the size of each QR module (pixel) to 4.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated QR code as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"QR code saved to {outputPath}");
    }
}