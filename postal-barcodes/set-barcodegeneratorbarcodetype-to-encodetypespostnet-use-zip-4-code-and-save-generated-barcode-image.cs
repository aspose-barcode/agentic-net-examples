// Title: Generate a Postnet barcode for a ZIP+4 code and save as PNG
// Description: Demonstrates creating a Postnet barcode using a 9‑digit ZIP+4 value and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.Postnet. Typical use cases include encoding US postal ZIP+4 codes for mailing applications. Developers often need to customize dimensions and output formats, making this a reference for common barcode creation tasks.
// Prompt: Set BarcodeGenerator.BarcodeType to EncodeTypes.Postnet, use a ZIP+4 code, and save the generated barcode image.
// Tags: postnet, barcode generation, png, aspose.barcodes, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Postnet barcode for a ZIP+4 code and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the output directory, generates the barcode, and writes the file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "Postnet_ZipPlus4.png");

        // ZIP+4 code (9 digits) to encode in the barcode
        string zipPlus4 = "123456789";

        // Create a BarcodeGenerator for Postnet using the ZIP+4 value
        using (var generator = new BarcodeGenerator(EncodeTypes.Postnet, zipPlus4))
        {
            // Optional appearance settings: module size, bar height, and short bar height
            generator.Parameters.Barcode.XDimension.Pixels = 3;
            generator.Parameters.Barcode.BarHeight.Pixels = 50;
            generator.Parameters.Barcode.Postal.ShortBarHeight.Pixels = 20;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Postnet barcode saved to: {outputPath}");
    }
}