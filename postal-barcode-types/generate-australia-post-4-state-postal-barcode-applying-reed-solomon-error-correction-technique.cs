// Title: Generate Australia Post 4‑state postal barcode with Reed‑Solomon error correction
// Description: Demonstrates how to create an Australia Post 4‑state postal barcode using Aspose.BarCode, applying Reed‑Solomon error correction, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to configure and render postal symbologies. It uses the BarcodeGenerator class together with EncodeTypes and barcode parameter objects to customize appearance and encoding options. Developers often need such samples to quickly integrate postal barcode creation, apply specific encoding tables, and output images in common formats.
// Prompt: Generate an Australia Post 4‑state postal barcode applying Reed‑Solomon error correction technique.
// Tags: barcode symbology, australia post, reed-solomon, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates an Australia Post 4‑state postal barcode
/// with Reed‑Solomon error correction and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Prepares the output folder,
    /// configures the barcode generator, and writes the barcode image to disk.
    /// </summary>
    static void Main()
    {
        // Prepare output directory
        string outputDir = Path.Combine(Environment.CurrentDirectory, "Output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Sample Australia Post barcode data:
        // FCC = 62 (allows up to 5 CTable characters)
        // DPID = 01234567
        // Customer info = "AB" (2 characters, CTable)
        string codeText = "6201234567AB";

        // Full file path for the generated barcode image
        string outputPath = Path.Combine(outputDir, "AustraliaPost.png");

        // Generate the barcode using the AustraliaPost symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, codeText))
        {
            // Set basic appearance: module size and bar height
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.BarHeight.Pixels = 50;

            // Use the CTable encoding for customer information (letters and digits)
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;

            // Save the barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Australia Post barcode saved to: {outputPath}");
    }
}