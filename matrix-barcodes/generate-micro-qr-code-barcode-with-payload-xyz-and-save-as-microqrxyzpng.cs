// Title: Generate a Micro QR Code barcode and save as PNG
// Description: This example creates a Micro QR Code containing the text "XYZ" and writes it to a PNG image file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation, focusing on Micro QR Code creation. It uses the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to configure and render the barcode, a common task for developers needing compact QR codes for product labeling, inventory, or mobile scanning. This example belongs to the barcode generation category, illustrating how to set dimensions and export images in various formats.
// Prompt: Generate a Micro QR Code barcode with payload "XYZ" and save as MicroQrXYZ.png.
// Tags: microqr, barcode generation, png, aspose.barcode, encode types, qrcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Micro QR Code barcode using Aspose.BarCode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode and writes the output image.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MicroQrXYZ.png");

        // Initialize the barcode generator for Micro QR Code with the payload "XYZ".
        using (var generator = new BarcodeGenerator(EncodeTypes.MicroQR, "XYZ"))
        {
            // Set the X-dimension (module size) to 4 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}