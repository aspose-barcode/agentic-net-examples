// Title: Generate QR Code with Extended Mode, Plain Text and Multiple ECIs
// Description: Demonstrates how to create a QR Code in Extended mode that includes plain text and multiple ECI segments, then saves it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, QrExtCodetextBuilder, and QR encoding settings. It illustrates typical scenarios where developers need to embed multilingual data and plain text within a single QR Code using Extended mode. Such examples help developers understand how to combine different ECI encodings and plain segments for internationalized barcode solutions.
// Prompt: Generate QR Code using Extended mode with plain text and multiple ECIs, save to "qr_extended_multi_eci.png".
// Tags: qr code, extended mode, eci, png, aspose.barcode, generation

using System;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR Code in Extended mode with plain text and multiple ECI segments.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the extended codetext, configures the QR generator, and saves the image.
    /// </summary>
    static void Main()
    {
        // Output file name
        const string outputPath = "qr_extended_multi_eci.png";

        // Build extended codetext containing multiple ECI segments and a plain text segment
        QrExtCodetextBuilder builder = new QrExtCodetextBuilder();
        builder.AddECICodetext(ECIEncodings.UTF8, "Hello");          // English text using UTF-8
        builder.AddECICodetext(ECIEncodings.Win1251, "Привет");    // Russian text using Windows-1251
        builder.AddPlainCodetext("Plain text");                    // Plain (non‑ECI) segment
        string extendedCodetext = builder.GetExtendedCodetext();

        // Create a QR Code generator with the extended codetext
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, extendedCodetext))
        {
            // Set QR encoding mode to Extended to support multiple ECIs
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Extended;

            // Save the generated QR Code as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"QR code saved to {outputPath}");
    }
}