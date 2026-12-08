// Title: Generate GS1 QR Code barcode and save as PNG
// Description: Demonstrates creating a GS1 QR Code with a specific data string and pixel dimension, then saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.GS1QR. It shows setting barcode parameters such as XDimension and exporting the result to common image formats. Developers working with product identification, inventory, or mobile scanning often need to generate GS1 QR codes programmatically.
// Prompt: Create a GS1 QR Code barcode with CodeText "(01)45645645645648" and XDimension.Pixels 4, then save PNG.
// Tags: gs1qr, qr code, barcode generation, png, aspose.barcode, xdimension, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 QR Code barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its dimensions, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1qr.png");

        // Initialize the barcode generator with GS1 QR symbology and the required code text
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1QR, "(01)45645645645648"))
        {
            // Set the module size (X dimension) to 4 pixels
            gen.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a PNG image to the specified path
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}