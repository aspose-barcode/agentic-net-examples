// Title: Generate QR code with custom X-dimension and save as PNG
// Description: Demonstrates creating a QR code with alphanumeric text "NEWQR1", setting the module size to 11 pixels, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.QR. It shows configuring barcode parameters such as XDimension, a common requirement when customizing QR code size for printing or display. Developers often need to generate QR codes programmatically, adjust module dimensions, and export them to image formats like PNG.
// Prompt: Generate a QR code with alphanumeric CodeText "NEWQR1", set XDimension.Pixels to 11, save as PNG.
// Tags: qr code, alphanumeric, xdimension, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR code with a specific X-dimension and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a QR code, configures its module size, saves it, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputFile = "newqr.png";

        // Initialize the barcode generator for a QR code with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "NEWQR1"))
        {
            // Set the size of each QR module (pixel dimension).
            generator.Parameters.Barcode.XDimension.Pixels = 11;

            // Save the generated QR code as a PNG image.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Output the full path of the saved image for verification.
        Console.WriteLine($"QR code saved to {Path.GetFullPath(outputFile)}");
    }
}