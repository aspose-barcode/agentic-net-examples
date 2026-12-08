// Title: Generate QR Code with Alphanumeric Text and Custom Module Size
// Description: Demonstrates creating a QR code with the alphanumeric text "VARIANTB", setting the module size to 6 pixels, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.QR. It shows configuring barcode parameters such as XDimension and exporting the result in common image formats. Developers working with QR code creation, custom sizing, and image output will find this pattern useful.
// Prompt: Generate a QR code with alphanumeric CodeText "VARIANTB", set XDimension.Pixels to 6, save as PNG.
// Tags: qr, barcode, generation, png, aspose.barcode, xdimension

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR code with custom module size and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputFile = "qr_variantb.png";

        // Create a BarcodeGenerator for QR code with the specified alphanumeric text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "VARIANTB"))
        {
            // Set the module (X dimension) size to 6 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 6f;

            // Save the generated QR code as a PNG image.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR code image was saved.
        Console.WriteLine($"QR code saved to {outputFile}");
    }
}