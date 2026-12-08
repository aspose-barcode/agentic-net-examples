// Title: Generate GS1 QR Code and save as PNG
// Description: Demonstrates creating a GS1 QR Code barcode with a specific Application Identifier string and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.GS1QR. Developers commonly need to generate GS1 QR codes for product identification, inventory, and supply chain applications, and this snippet shows setting dimensions and exporting to common image formats.
// Prompt: Generate a GS1 QR Code barcode with CodeText "(01)11111111111113(17)250101" and save PNG.
// Tags: gs1qr, qr code, barcode generation, png, aspose.barcode, encode types, image export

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
    /// Entry point. Creates the barcode, configures dimensions, saves the image, and writes the output path to console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1qr.png");
        // GS1 QR Code data with Application Identifiers for GTIN and expiration date
        string codeText = "(01)11111111111113(17)250101";

        // Initialize generator with GS1 QR symbology and the code text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1QR, codeText))
        {
            // Set the module size (X-dimension) to 8 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 8;
            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"GS1 QR Code saved to: {outputPath}");
    }
}