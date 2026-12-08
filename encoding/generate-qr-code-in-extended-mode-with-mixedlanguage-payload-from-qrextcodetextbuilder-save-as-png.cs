// Title: Generate QR Code in Extended Mode with Mixed-Language Payload
// Description: Demonstrates creating a QR code using Aspose.BarCode in Extended mode with a payload that contains multiple languages and encodings, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on QR code creation with extended encoding. It showcases the use of QrExtCodetextBuilder to combine different ECI encodings, the EncodeTypes.QR and QREncodeMode.Extended settings, and saving the result with BarCodeImageFormat.Png. Developers working with multilingual QR codes or needing precise control over encoding will find this pattern useful.
// Prompt: Generate a QR code in Extended mode with mixed-language payload from QrExtCodetextBuilder, save as PNG.
// Tags: qr code, extended mode, mixed language, png, aspose.barcode, generation, qrextcodetextbuilder

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a QR code in Extended mode with a mixed‑language payload and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds an extended codetext with Cyrillic and Japanese characters, generates the QR code, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Build a mixed‑language extended codetext using different ECI encodings.
        QrExtCodetextBuilder builder = new QrExtCodetextBuilder();
        builder.AddECICodetext(ECIEncodings.Win1251, "Слово");          // Cyrillic (Windows‑1251)
        builder.AddECICodetext(ECIEncodings.UTF8, "常に先");            // Japanese (UTF‑8)
        builder.AddECICodetext(ECIEncodings.UTF16BE, "を行く");        // Japanese (UTF‑16BE)
        builder.AddPlainCodetext("Aspose");                           // Plain ASCII

        // Retrieve the combined extended codetext string.
        string extendedText = builder.GetExtendedCodetext();

        // Determine the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_extended.png");

        // Generate the QR code using Extended mode.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, extendedText))
        {
            // Set the module size (pixel dimension) of the QR code.
            generator.Parameters.Barcode.XDimension.Pixels = 8;

            // Enable Extended encoding mode for QR codes.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Extended;

            // Optional: display text beneath the QR code.
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "Extended mode";

            // Save the generated QR code as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved.
        Console.WriteLine($"QR code saved to: {outputPath}");
    }
}