// Title: Generate QR Code with Fixed Dimensions
// Description: Demonstrates how to create a QR Code barcode using Aspose.BarCode, set a specific module size, disable automatic sizing, and enforce a fixed image width and height.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and AutoSizeMode to produce custom-sized barcodes. Typical use cases include generating QR codes for marketing materials, product labeling, or mobile app integration where exact image dimensions are required. Developers often need to control module size and image dimensions to meet design specifications or fit within UI constraints.
// Prompt: Generate QR Code barcode and disable automatic size to enforce fixed dimensions.
// Tags: qr code, barcode generation, fixed size, autosizemode, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR Code barcode with fixed dimensions using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the QR Code and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "qr_fixed.png");

        // Initialize the barcode generator for QR Code with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Code"))
        {
            // Set the module (pixel) size of the QR Code
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Disable automatic sizing and enforce a fixed image size (300x300 pixels)
            generator.Parameters.AutoSizeMode = AutoSizeMode.Nearest;
            generator.Parameters.ImageWidth.Pixels = 300f;
            generator.Parameters.ImageHeight.Pixels = 300f;

            // Save the generated barcode as a PNG image
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR Code image was saved
        Console.WriteLine($"QR Code saved to: {outputFile}");
    }
}