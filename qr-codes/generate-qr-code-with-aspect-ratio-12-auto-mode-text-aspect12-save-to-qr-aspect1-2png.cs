// Title: Generate QR Code with custom aspect ratio using Aspose.BarCode
// Description: Demonstrates how to create a QR code with an aspect ratio of 1.2 in Auto encode mode and save it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure QR code parameters such as encode mode, module size, and aspect ratio. It uses the BarcodeGenerator, EncodeTypes, QREncodeMode, and BarCodeImageFormat classes, which are commonly employed by developers to produce customized barcodes for web, mobile, and print applications. Typical use cases include generating QR codes for marketing, product tracking, and data sharing where visual dimensions must meet specific design requirements.
// Prompt: Generate QR Code with aspect ratio 1.2, Auto mode, text "Aspect1.2", save to "qr_aspect1_2.png".
// Tags: qr code, aspect ratio, auto mode, png, aspose.barcode, generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR code with a specific aspect ratio and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a QR code with aspect ratio 1.2 in Auto mode and writes it to a file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file name.
        const string outputPath = "qr_aspect1_2.png";

        // Initialize the barcode generator for QR code with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Aspect1.2"))
        {
            // Optional: set the size of a single QR module (pixel dimension).
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Configure the QR code to use automatic encoding mode.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Auto;

            // Set the QR code's aspect ratio to 1.2.
            generator.Parameters.Barcode.QR.AspectRatio = 1.2f;

            // Save the generated QR code as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"QR code saved to {outputPath}");
    }
}