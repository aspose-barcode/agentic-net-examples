// Title: Generate QR Code with Auto Encode Mode and Save as PNG
// Description: This example creates a QR Code containing the text "Sample123" using Aspose.BarCode's auto encoding mode and saves the image as a PNG file.
// Category-Description: Demonstrates barcode generation with Aspose.BarCode, focusing on QR Code creation. It showcases the BarcodeGenerator class, EncodeTypes enumeration, QREncodeMode setting, and BarCodeImageFormat for output. Typical use cases include generating QR codes for URLs, product identifiers, or contact information, where developers need quick, programmatic image creation.
// Prompt: Generate QR Code using Auto mode with text "Sample123", save to "qr_auto.png".
// Tags: qr code, auto mode, generation, png, aspose.barcode, barcodegenerator, encode types

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR Code with auto encoding mode using Aspose.BarCode and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the QR code and writes the output file path to console.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputFile = "qr_auto.png";

        // Initialize the barcode generator for QR symbology with the desired text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.QR, "Sample123"))
        {
            // Set the QR encoding mode to Auto, allowing the library to choose the optimal version.
            gen.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Auto;

            // Save the generated QR code image in PNG format.
            gen.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR code image has been saved.
        Console.WriteLine($"QR code saved to {outputFile}");
    }
}