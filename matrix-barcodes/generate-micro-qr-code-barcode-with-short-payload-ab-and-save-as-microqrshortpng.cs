// Title: Generate Micro QR Code with short payload and save as PNG
// Description: Demonstrates creating a Micro QR Code barcode containing the short string "AB" using Aspose.BarCode and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the EncodeTypes.MicroQR enum with the BarcodeGenerator class to produce barcodes. Typical use cases include embedding compact data in product labels or mobile applications where space is limited. Developers often need to generate, customize, and export barcode images in various formats such as PNG, JPEG, or SVG.
// Prompt: Generate a Micro QR Code barcode with short payload "AB" and save as MicroQrShort.png.
// Tags: microqr, barcode, generation, png, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Micro QR Code barcode with a short payload and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Creates the barcode and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MicroQrShort.png");

        // Initialize the barcode generator for Micro QR symbology with the payload "AB".
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.MicroQR, "AB"))
        {
            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Micro QR Code saved to: {outputPath}");
    }
}