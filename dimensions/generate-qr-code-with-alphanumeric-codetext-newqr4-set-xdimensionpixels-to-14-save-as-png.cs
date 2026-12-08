// Title: Generate QR Code with Custom XDimension and Save as PNG
// Description: This example creates a QR code containing the alphanumeric text "NEWQR4", sets the module size to 14 pixels, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode generation of QR symbology, covering configuration of barcode parameters such as XDimension and image export. Useful for developers needing to programmatically create QR codes with specific sizing and format using the BarcodeGenerator and related classes.
// Prompt: Generate a QR code with alphanumeric CodeText "NEWQR4", set XDimension.Pixels to 14, save as PNG.
// Tags: qr, barcode, generation, png, aspose.barcode, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR code with a custom XDimension and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "newqr.png");

        // Initialize the barcode generator for QR code symbology with the specified alphanumeric text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "NEWQR4"))
        {
            // Set the size of a single QR module (XDimension) to 14 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 14f;

            // Save the generated QR code image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR code image has been saved.
        Console.WriteLine($"QR code saved to {outputPath}");
    }
}