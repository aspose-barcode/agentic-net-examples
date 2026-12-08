// Title: Generate QR Code with Custom XDimension
// Description: Demonstrates creating a QR code with alphanumeric text "NEWQR3", setting the module size to 13 pixels, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.QR. It shows configuring barcode parameters such as XDimension, and exporting the result to common image formats. Developers working with QR code creation, custom sizing, and image output will find this pattern useful.
// Prompt: Generate a QR code with alphanumeric CodeText "NEWQR3", set XDimension.Pixels to 13, save as PNG.
// Tags: qr, barcode, generation, png, aspose.barcode, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR code with a custom XDimension and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates output directory, generates the QR code, and writes the result path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the PNG file.
        string outputPath = Path.Combine(outputDir, "qr_newqr3.png");

        // Initialize the barcode generator for a QR code with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "NEWQR3"))
        {
            // Set the module (X) dimension to 13 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 13;

            // Save the generated QR code as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR code image was saved.
        Console.WriteLine($"QR code saved to: {outputPath}");
    }
}