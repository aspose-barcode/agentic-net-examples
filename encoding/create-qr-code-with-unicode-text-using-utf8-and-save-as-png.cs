// Title: Generate QR Code with Unicode Text and Save as PNG
// Description: Demonstrates how to create a QR Code containing Unicode characters using UTF-8 encoding and save it as a PNG image with Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure QR Code parameters such as encode mode and ECI encoding. It shows the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce images. Developers often need to generate QR codes with international text for marketing, authentication, or data‑sharing scenarios.
// Prompt: Create a QR Code with Unicode text "こんにちは世界" using UTF-8 and save as PNG.
// Tags: qr, unicode, utf-8, png, generation, aspose.barcode, barcodegenerator

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR Code containing Unicode text and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_unicode.png");

        // Initialize the barcode generator for QR Code symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR))
        {
            // Set QR encoding mode to automatic detection.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Auto;

            // Specify UTF-8 as the ECI (Extended Channel Interpretation) encoding.
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Assign the Unicode text to be encoded, using UTF-8 encoding.
            generator.SetCodeText("こんにちは世界", Encoding.UTF8);

            // Save the generated QR Code as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR code image has been saved.
        Console.WriteLine($"QR code saved to: {outputPath}");
    }
}