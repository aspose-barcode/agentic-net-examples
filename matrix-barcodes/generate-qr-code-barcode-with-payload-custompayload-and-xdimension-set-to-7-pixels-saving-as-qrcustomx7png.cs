// Title: Generate QR Code with custom X-dimension
// Description: Demonstrates creating a QR Code barcode with a custom payload and setting the X-dimension to 7 pixels, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class to produce QR Code symbology. It shows configuring barcode parameters such as XDimension and saving the result in PNG format. Developers working with barcode creation, especially QR codes, can use this pattern for custom sizing and image output.
// Prompt: Generate a QR Code barcode with payload "CustomPayload" and XDimension set to 7 pixels, saving as QrCustomX7.png.
// Tags: qr, barcode generation, png, aspose.barcode, xdimension

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR Code barcode with a custom X-dimension and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures its X-dimension, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "QrCustomX7.png");

        // Initialize the barcode generator with QR Code symbology and the desired payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "CustomPayload"))
        {
            // Set the X-dimension (module size) to 7 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 7f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }
    }
}