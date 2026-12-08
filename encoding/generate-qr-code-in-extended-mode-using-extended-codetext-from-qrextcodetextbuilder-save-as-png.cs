// Title: Generate QR Code in Extended Mode with Custom Codetext
// Description: Demonstrates creating a QR code using Aspose.BarCode's extended codetext builder, configuring extended encoding mode, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use BarcodeGenerator together with QrExtCodetextBuilder to produce QR codes in Extended mode. It covers key API classes such as EncodeTypes, QREncodeMode, and BarCodeImageFormat, which are commonly used by developers to create high‑density QR symbols with mixed plain and ECI‑encoded data for multilingual applications.
// Prompt: Generate a QR code in Extended mode using extended codetext from QrExtCodetextBuilder, save as PNG.
// Tags: qr, extended, barcode, generation, png, aspose.barcode, qrextcodetextbuilder, qrencode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a QR code in Extended mode using a mixed plain and ECI‑encoded codetext,
/// then saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds extended codetext, configures the QR generator,
    /// and writes the barcode image to the file system.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_extended.png");

        // Build extended codetext: plain "Hello" followed by UTF‑8 encoded "World".
        var textBuilder = new QrExtCodetextBuilder();
        textBuilder.AddPlainCodetext("Hello");
        textBuilder.AddECICodetext(ECIEncodings.UTF8, "World");

        // Create a QR code generator using the extended codetext.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, textBuilder.GetExtendedCodetext()))
        {
            // Set the module size (pixel dimension) of the QR code.
            generator.Parameters.Barcode.XDimension.Pixels = 8f;

            // Enable Extended encoding mode for the QR symbol.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Extended;

            // Optional: set a human‑readable text displayed below the barcode.
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "Extended mode";

            // Save the generated QR code as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved.
        Console.WriteLine($"QR code saved to: {outputPath}");
    }
}