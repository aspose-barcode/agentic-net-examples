// Title: Generate Rectangular Micro QR Code (R15x99) and Save as PNG
// Description: Demonstrates how to create a rectangular Micro QR Code using Aspose.BarCode, set a specific version, and save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of EncodeTypes, BarcodeGenerator, and QR code parameters to produce custom QR symbols. Typical use cases include generating machine-readable tags for inventory, packaging, or product authentication where a rectangular Micro QR format is required. Developers often need to select a QR version, configure encoding options, and export the result to common image formats.
// Prompt: Generate Rectangular Micro QR Code version R15x101 using Auto mode with text "Rect15", save to "rectmicro_r15x101.png".
// Tags: barcode, microqr, rectangular, generation, png, aspose.barcode, encode, version

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a rectangular Micro QR Code and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Output file name for the generated barcode image.
        const string outputFile = "rectmicro_r15x101.png";

        // Initialize the barcode generator with the RectMicroQR symbology and the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.RectMicroQR, "Rect15"))
        {
            // Set the QR version to the nearest available size (R15x99) because R15x101 is not supported.
            generator.Parameters.Barcode.QR.RectMicroQrVersion = Aspose.BarCode.Generation.RectMicroQRVersion.R15x99;

            // Auto mode is the default; no additional settings are required.
            // Save the generated barcode as a PNG file.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Rectangular Micro QR Code saved to {outputFile}");
    }
}