// Title: Generate a GS1 QR Code and save as PNG
// Description: Demonstrates creating a GS1 QR Code barcode with a specific GS1 Application Identifier and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.GS1QR. It shows how to configure barcode parameters such as X-dimension and export the barcode to common image formats. Developers working with GS1 data carriers, QR codes, or needing to produce barcode images programmatically will find this pattern useful.
// Prompt: Create a GS1 QR Code barcode using CodeText "(01)55555555555555" and store PNG.
// Tags: gs1qr, qr code, barcode generation, png output, aspose.barcode, encode types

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
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1qr.png");
        // GS1 Application Identifier (01) with a 14‑digit GTIN
        string codeText = "(01)55555555555555";

        // Initialize the barcode generator for GS1 QR with the specified code text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1QR, codeText))
        {
            // Set the X-dimension (module size) to 8 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 8f;
            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"GS1 QR Code saved to: {outputPath}");
    }
}