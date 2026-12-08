// Title: Generate a GS1 QR Code barcode and save as PNG
// Description: Demonstrates creating a GS1 QR Code with a specific GS1 Application Identifier and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.GS1QR. Typical use cases include encoding product identifiers for retail, inventory, or logistics systems where GS1 QR codes are required. Developers often need to set barcode dimensions, customize appearance, and export the result to common image formats.
// Prompt: Create a GS1 QR Code barcode with CodeText "(01)44444444444442" and XDimension.Pixels 3, then save PNG.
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
    /// Entry point of the example. Generates the barcode, configures its X-dimension, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1qr.png");

        // Initialize the barcode generator with GS1 QR encoding and the required GS1 Application Identifier data.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1QR, "(01)44444444444442"))
        {
            // Set the X-dimension (module size) to 3 pixels.
            gen.Parameters.Barcode.XDimension.Pixels = 3;

            // Save the generated barcode as a PNG image to the specified path.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the PNG file was saved.
        Console.WriteLine($"GS1 QR Code saved to: {outputPath}");
    }
}