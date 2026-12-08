// Title: Generate QR Code and Log Generation Parameters
// Description: Demonstrates how to create a QR Code barcode using Aspose.BarCode, configure its properties, and output detailed generation settings for debugging.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and QR-specific parameters such as error correction level, ECI encoding, and padding. Developers often need to generate QR codes with custom dimensions and retrieve configuration details for troubleshooting or logging purposes. The snippet illustrates typical steps for creating, configuring, and saving a QR Code image in PNG format.
// Prompt: Generate QR Code barcode and log detailed generation parameters for debugging purposes.
// Tags: qr code, barcode generation, debugging, aspnet, aspose.barcode, png, qrcode, parameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a QR Code barcode, logs its generation parameters,
/// and saves the image to a temporary folder.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the text to encode in the QR Code.
        string codeText = "Hello, Aspose QR!";

        // Determine a temporary output directory and ensure it exists.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeQrDemo");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the resulting PNG image.
        string outputPath = Path.Combine(outputDir, "qr.png");

        // Initialize the barcode generator for QR encoding with the specified text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Set the size of a single QR module (pixel dimension).
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Configure QR-specific settings: error correction level and character encoding.
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Apply uniform padding around the barcode (in points).
            generator.Parameters.Barcode.Padding.Left.Point = 2f;
            generator.Parameters.Barcode.Padding.Top.Point = 2f;
            generator.Parameters.Barcode.Padding.Right.Point = 2f;
            generator.Parameters.Barcode.Padding.Bottom.Point = 2f;

            // Log the generation parameters for debugging purposes.
            Console.WriteLine("QR Code Generation Parameters:");
            Console.WriteLine($"CodeText: {generator.CodeText}");
            Console.WriteLine($"XDimension (Pixels): {generator.Parameters.Barcode.XDimension.Pixels}");
            Console.WriteLine($"ErrorLevel: {generator.Parameters.Barcode.QR.ErrorLevel}");
            Console.WriteLine($"ECIEncoding: {generator.Parameters.Barcode.QR.ECIEncoding}");
            Console.WriteLine($"Padding (Points) L:{generator.Parameters.Barcode.Padding.Left.Point} " +
                              $"T:{generator.Parameters.Barcode.Padding.Top.Point} " +
                              $"R:{generator.Parameters.Barcode.Padding.Right.Point} " +
                              $"B:{generator.Parameters.Barcode.Padding.Bottom.Point}");

            // Save the generated QR Code image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR code image has been saved.
        Console.WriteLine($"QR code image saved to: {outputPath}");
    }
}