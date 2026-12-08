// Title: Generate GS1 QR Code and Save as PNG
// Description: Demonstrates creating a GS1 QR code with specific data and saving it as a PNG image using Aspose.BarCode.
// Category-Description: This example belongs to the barcode generation category of Aspose.BarCode. It shows how to use the EncodeTypes enumeration and BarcodeGenerator class to produce GS1 QR codes, configure barcode parameters such as X‑dimension, and export the result to common image formats. Developers often need to embed product identifiers (e.g., GTIN, lot numbers) in QR codes for inventory and traceability, and this pattern illustrates the typical workflow.
// Prompt: Create a QR code encoding GS1 data "(01)55555555555555(10)LOT123", using EncodeTypes.GS1QR, save as PNG.
// Tags: gs1,qr,barcode,generation,png,aspose.barcode,encode-types,barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 QR code and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1qr.png");

        // GS1 data to encode: GTIN (01) and lot number (10).
        string gs1Data = "(01)55555555555555(10)LOT123";

        // Create a barcode generator for GS1 QR with the specified data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1QR, gs1Data))
        {
            // Set the X‑dimension (module size) to 8 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 8;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the PNG file was saved.
        Console.WriteLine($"GS1 QR code saved to: {outputPath}");
    }
}