// Title: Generate QR Code with Custom XDimension and Save as PNG
// Description: This example creates a QR code containing the alphanumeric text "GAMMAZ", sets the module size to 9 pixels, and saves the image as a PNG file.
// Category-Description: Demonstrates basic barcode generation using Aspose.BarCode. The example utilizes the BarcodeGenerator class with EncodeTypes.QR, configures barcode parameters such as XDimension, and saves the result in a common image format. Developers working with QR codes often need to control module size for readability and integrate generated images into applications or reports.
// Prompt: Generate a QR code with alphanumeric CodeText "GAMMAZ", set XDimension.Pixels to 9, save as PNG.
// Tags: qr code, barcode generation, xdimension, png, aspose.barcode, encode types, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR code with a specific XDimension and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the QR code and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command-line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_gammaz.png");

        // Create a BarcodeGenerator for QR encoding with the specified alphanumeric text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "GAMMAZ"))
        {
            // Set the size of each QR module (pixel dimension) to 9 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 9f;

            // Save the generated QR code image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR code image has been saved.
        Console.WriteLine($"QR code saved to {outputPath}");
    }
}