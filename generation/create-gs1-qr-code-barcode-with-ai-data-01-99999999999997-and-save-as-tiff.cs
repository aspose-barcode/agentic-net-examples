// Title: Generate GS1 QR Code and Save as TIFF
// Description: Demonstrates creating a GS1 QR Code barcode with AI data "(01)99999999999997" and saving it as a TIFF image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It showcases the use of the BarcodeGenerator class with EncodeTypes.GS1QR to produce GS1 QR Code symbols, a common requirement for product identification and supply‑chain labeling. Typical use cases include embedding application identifiers (AI) in QR codes for retail, logistics, and inventory systems. Developers often need to configure barcode parameters such as module size and export the result in various image formats like TIFF, PNG, or JPEG.
// Prompt: Create a GS1 QR Code barcode with AI data "(01)99999999999997" and save as TIFF.
// Tags: gs1qr, qr code, barcode generation, tiff, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 QR Code barcode and saves it as a TIFF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file name.
        string outputPath = "gs1qr.tiff";

        // Create a BarcodeGenerator for GS1 QR Code with the specified AI data.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1QR, "(01)99999999999997"))
        {
            // Optional: set the module (pixel) size of the barcode.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode image in TIFF format.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Output the full path of the saved TIFF file.
        Console.WriteLine($"GS1 QR Code saved to: {Path.GetFullPath(outputPath)}");
    }
}