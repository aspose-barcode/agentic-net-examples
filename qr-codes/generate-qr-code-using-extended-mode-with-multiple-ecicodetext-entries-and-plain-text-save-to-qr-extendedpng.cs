// Title: Generate QR Code in Extended Mode with Multiple ECICodetext Entries
// Description: Demonstrates how to create a QR code using Aspose.BarCode's extended encoding mode, combining different ECI character sets and plain text, and save it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on QR code creation with advanced encoding options. It showcases the use of QrExtCodetextBuilder to compose extended codetext, the QREncodeMode.Extended setting, and common API classes such as BarcodeGenerator, EncodeTypes, and BarCodeImageFormat. Developers working with multi-language QR codes or needing precise control over encoded data will find this pattern useful.
// Prompt: Generate QR Code using Extended mode with multiple ECICodetext entries and plain text, save to "qr_extended.png".
// Tags: qr code, extended mode, eci, aspose.barcode, png, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a QR code in extended mode with mixed ECI and plain text content.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds extended codetext, generates the QR code, and saves it as a PNG image.
    /// </summary>
    static void Main()
    {
        // Output file name
        string outputPath = "qr_extended.png";

        // Build extended codetext with multiple ECICodetext entries and plain text
        QrExtCodetextBuilder builder = new QrExtCodetextBuilder();
        // Add text encoded with Windows-1251 (Cyrillic) character set
        builder.AddECICodetext(ECIEncodings.Win1251, "Aspose");
        // Add text encoded with UTF-8 that contains Unicode characters
        builder.AddECICodetext(ECIEncodings.UTF8, "犬Right狗");
        // Append plain (non‑ECI) text
        builder.AddPlainCodetext("Plain text");

        // Retrieve the combined extended codetext string
        string extendedCodetext = builder.GetExtendedCodetext();

        // Create a barcode generator for QR code using the extended codetext
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, extendedCodetext))
        {
            // Set QR encode mode to Extended to interpret the mixed ECI data
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Extended;

            // Optional: display a human‑readable caption under the QR code
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "Extended mode";

            // Save the generated QR code image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"QR Code saved to {Path.GetFullPath(outputPath)}");
    }
}