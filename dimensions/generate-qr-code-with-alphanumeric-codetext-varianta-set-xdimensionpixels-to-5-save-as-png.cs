// Title: Generate QR Code with Custom XDimension and Save as PNG
// Description: This example creates a QR code containing the alphanumeric text "VARIANTA", sets the module size to 5 pixels, and saves the image as a PNG file.
// Category-Description: Demonstrates basic barcode generation using Aspose.BarCode. It covers creating a BarcodeGenerator, configuring barcode parameters such as XDimension, and exporting the result to common image formats. Developers working with QR codes, customizing size, or integrating barcode creation into .NET applications will find this pattern useful.
// Prompt: Generate a QR code with alphanumeric CodeText "VARIANTA", set XDimension.Pixels to 5, save as PNG.
// Tags: qr, barcode, generation, png, aspose.barcode, xdimension, alphanumeric

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR code with custom XDimension and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the QR code, configures its size, saves the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_varianta.png");

        // Initialize the barcode generator for QR type with the specified alphanumeric text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "VARIANTA"))
        {
            // Set the module (X) dimension to 5 pixels to control QR code size.
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Save the generated QR code as a PNG image to the output path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location where the QR code image was saved.
        Console.WriteLine($"QR code saved to: {outputPath}");
    }
}