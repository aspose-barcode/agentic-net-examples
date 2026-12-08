// Title: Generate QR Code with specific version and aspect ratio
// Description: Demonstrates how to create a QR Code with version 8 and an aspect ratio of 1.5 using Aspose.BarCode, then save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and QR parameters such as Version and AspectRatio. Developers commonly need to customize QR Code dimensions for branding or layout requirements, and this snippet shows the typical API calls for setting those properties and exporting the result.
// Prompt: Generate QR Code with version 8, aspect ratio 1.5, Auto mode, text "Aspect1.5", save to "qr_aspect1_5.png".
// Tags: qr code, generation, png, aspose.barcode, barcodegenerator, encode types, qr version, aspect ratio

using System;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR Code with version 8 and an aspect ratio of 1.5,
/// then saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the QR Code and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputPath = "qr_aspect1_5.png";

        // Initialize the barcode generator for QR Code with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Aspect1.5"))
        {
            // Set the module size (X dimension) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Specify QR Code version 8.
            generator.Parameters.Barcode.QR.Version = QRVersion.Version08;

            // Set the aspect ratio to 1.5 (width/height).
            generator.Parameters.Barcode.QR.AspectRatio = 1.5f;

            // Save the generated QR Code as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"QR code saved to {outputPath}");
    }
}