// Title: Generate GS1 QR Code and Save as PNG
// Description: Demonstrates creating a GS1 QR code with specific data and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.GS1QR to produce GS1‑compliant QR codes. Typical use cases include encoding product identifiers, batch numbers, or other GS1 data for inventory and logistics applications. Developers often need to configure barcode parameters such as X‑dimension and export the result to common image formats like PNG.
// Prompt: Create a QR code encoding GS1 formatted data "(01)12345678901231(10)ABC123", using EncodeTypes.GS1QR, save as PNG.
// Tags: gs1qr,qr code,barcode generation,aspose.barcode,png,encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 QR code and saving it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures its dimensions, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1qr.png");

        // GS1 formatted data to encode: Application Identifier (01) for GTIN and (10) for batch/lot number.
        string codeText = "(01)12345678901231(10)ABC123";

        // Initialize the barcode generator with GS1 QR symbology and the specified data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1QR, codeText))
        {
            // Set the X‑dimension (module size) to 8 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 8;

            // Save the generated barcode as a PNG image to the output path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the PNG file has been saved.
        Console.WriteLine($"GS1 QR code saved to: {outputPath}");
    }
}