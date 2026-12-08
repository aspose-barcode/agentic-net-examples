// Title: Generate Extended QR Code with UTF-8 ECI Data
// Description: Demonstrates creating a QR code with an extended ECI segment using Aspose.BarCode, encoding UTF-8 data and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on QR code creation with extended encoding modes. It showcases the use of QrExtCodetextBuilder to embed ECI (Extended Channel Interpretation) data, the QREncodeMode.Extended setting, and common generator parameters. Developers working with QR codes that require custom character sets or additional data chunks will find this pattern useful for producing compliant barcodes.
// Prompt: Build an extended QR code adding ECI chunk "UTF8:DataOne" using QrExtCodetextBuilder, set QREncodeMode.Extended, save as PNG.
// Tags: qr, extended, eci, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an extended QR code containing an ECI segment with UTF-8 encoded data.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the QR code and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ExtendedQR.png");

        // Build the extended codetext with an ECI segment (UTF-8 encoding) and the data "DataOne".
        QrExtCodetextBuilder builder = new QrExtCodetextBuilder();
        builder.AddECICodetext(ECIEncodings.UTF8, "DataOne");
        string extendedText = builder.GetExtendedCodetext();

        // Initialize the barcode generator for a QR code using the extended codetext.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, extendedText))
        {
            // Set the QR encoding mode to Extended to support the ECI segment.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Extended;

            // Optionally set a human‑readable display text for the QR code.
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "Extended QR";

            // Save the generated QR code as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR code image was saved.
        Console.WriteLine($"QR code saved to: {outputPath}");
    }
}