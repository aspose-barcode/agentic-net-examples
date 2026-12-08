// Title: Generate QR Code with Custom XDimension and Save as PNG
// Description: This example creates a QR code containing the alphanumeric text "NEWQR2", sets the module size to 12 pixels, and saves the image as a PNG file.
// Category-Description: This sample belongs to the barcode generation category of Aspose.BarCode for .NET. It demonstrates how to configure QR code parameters such as XDimension and export the result to common image formats. Developers often use these APIs to create QR codes for product labeling, marketing, or data encoding in applications.
// Prompt: Generate a QR code with alphanumeric CodeText "NEWQR2", set XDimension.Pixels to 12, save as PNG.
// Tags: qr code, generation, png, aspose.barcode, xdimension, alphanumeric

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR code with a custom XDimension and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "newqr.png");

        // Initialize the barcode generator for a QR code with the specified text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "NEWQR2"))
        {
            // Set the size of each QR module (pixel dimension) to 12.
            generator.Parameters.Barcode.XDimension.Pixels = 12f;

            // Save the generated QR code image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved QR code image.
        Console.WriteLine($"QR code saved to: {outputPath}");
    }
}