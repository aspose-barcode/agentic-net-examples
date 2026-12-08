// Title: Generate Extended QR Code and Save as PNG
// Description: Demonstrates how to build an extended QR code text using QrExtCodetextBuilder, configure the generator for Extended mode, and save the resulting QR code as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.QR, QREncodeMode.Extended, and QrExtCodetextBuilder. Developers creating QR codes with mixed character sets or extended encoding can refer to this pattern for building codetext and exporting images in common formats.
// Prompt: Generate a QR code in Extended mode using codetext built by QrExtCodetextBuilder, save as PNG.
// Tags: qr, extended, png, generation, aspose.barcode, qrextcodetextbuilder

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an extended QR code and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build extended QR code text using mixed plain and ECI-encoded segments.
        var textBuilder = new QrExtCodetextBuilder();
        textBuilder.AddPlainCodetext("Hello");
        textBuilder.AddECICodetext(ECIEncodings.UTF8, "世界");
        string extendedText = textBuilder.GetExtendedCodetext();

        // Determine the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ExtendedQR.png");

        // Generate the QR code with Extended encoding mode.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, extendedText))
        {
            // Set QR code to Extended mode to support the mixed codetext.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Extended;

            // Optional: set a human‑readable display text for the QR code.
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "Extended QR";

            // Save the generated QR code as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved.
        Console.WriteLine($"QR code saved to: {outputPath}");
    }
}