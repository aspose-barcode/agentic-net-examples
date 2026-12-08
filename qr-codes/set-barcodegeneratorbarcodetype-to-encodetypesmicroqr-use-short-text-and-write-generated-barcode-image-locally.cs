// Title: Generate a Micro QR barcode and save as PNG
// Description: Demonstrates creating a Micro QR barcode with short text using Aspose.BarCode and saving the image locally.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class together with EncodeTypes to produce various 2‑D symbologies. Typical use cases include creating QR or Micro QR codes for product labeling, mobile app linking, or inventory tracking. Developers often need to adjust parameters such as module size and output format, then persist the barcode image to a file.
// Prompt: Set BarcodeGenerator.BarcodeType to EncodeTypes.MicroQR, use short text, and write the generated barcode image locally.
// Tags: microqr, barcode generation, png, aspose.barcode, encode types, barcodegenerator

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Micro QR barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a BarcodeGenerator, configures it for Micro QR,
    /// adjusts the module size, and writes the resulting image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file name and the short text to encode.
        string outputPath = "MicroQR.png";
        string shortText = "A";

        // Initialize the generator with a placeholder QR type; the actual type will be set to Micro QR.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, shortText))
        {
            // Set the symbology to Micro QR.
            generator.BarcodeType = EncodeTypes.MicroQR;

            // Optional: adjust the size of each module (pixel dimension) for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}