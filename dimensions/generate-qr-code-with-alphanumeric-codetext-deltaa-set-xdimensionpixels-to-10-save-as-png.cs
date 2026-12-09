// Title: Generate QR Code with Custom XDimension and Save as PNG
// Description: Demonstrates creating a QR code with alphanumeric text "DELTAA", setting the module size via XDimension.Pixels, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use BarcodeGenerator with EncodeTypes.QR, configure barcode parameters such as XDimension, and export to common image formats. Developers often need to customize QR code size and output format for branding, marketing, or data‑encoding scenarios.
// Prompt: Generate a QR code with alphanumeric CodeText "DELTAA", set XDimension.Pixels to 10, save as PNG.
// Tags: qr-code, generation, png, aspose.barcode, xdimension, alphanumeric

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR code, customizes its module size, and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated QR code image.
        string outputPath = "qr.png";

        // Create a BarcodeGenerator for QR encoding with the specified alphanumeric text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "DELTAA"))
        {
            // Set the size of each QR module (pixel dimension) to 10.
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Save the generated QR code to a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR code image has been saved.
        Console.WriteLine($"QR code saved to {outputPath}");
    }
}