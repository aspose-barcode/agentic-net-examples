// Title: Generate a GS1 QR code and save as PNG
// Description: Demonstrates creating a GS1‑compliant QR code using Aspose.BarCode, encoding product and serial information, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.GS1QR. Typical use cases include encoding GS1 data for inventory, logistics, and traceability. Developers often need to set barcode parameters such as X‑dimension and export the image in common formats like PNG.
// Prompt: Create a QR code encoding GS1 formatted data "(01)98765432109879(21)XYZ789", using EncodeTypes.GS1QR, save as PNG.
// Tags: qr code, gs1, barcode generation, png, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 QR code and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1qr.png");

        // Initialize the barcode generator with GS1 QR encoding and the GS1 data string.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1QR, "(01)98765432109879(21)XYZ789"))
        {
            // Set the X-dimension (module width) to 8 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 8;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved QR code image.
        Console.WriteLine($"GS1 QR code saved to: {outputPath}");
    }
}