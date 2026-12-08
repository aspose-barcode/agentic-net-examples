// Title: Generate Extended QR Code with ECI Segment and Save as PNG
// Description: Demonstrates how to create an extended QR code that includes an ECI segment for ISO-8859-2 encoding using Aspose.BarCode, and saves the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode QR code generation category. It shows how to use QrExtCodetextBuilder to build extended QR code text, configure QREncodeMode.Extended, and output the barcode with BarcodeGenerator. Developers working with QR codes often need to embed ECI (Extended Channel Interpretation) data for different character sets, and this snippet illustrates the typical workflow for such scenarios.
// Prompt: Build an extended QR code adding ECI chunk "ISO-8859-2:DataTwo" using QrExtCodetextBuilder, set QREncodeMode.Extended, save as PNG.
// Tags: qr code, eci, extended, png, aspose.barcode, barcodegenerator, qrextcodetextbuilder, qrencondemode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating an extended QR code with an ISO‑8859‑2 ECI segment and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates and saves the QR code.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ExtendedQR.png");

        // Build the extended QR code text and add an ECI segment for ISO‑8859‑2 with the data "DataTwo".
        QrExtCodetextBuilder builder = new QrExtCodetextBuilder();
        builder.AddECICodetext(ECIEncodings.ISO_8859_2, "DataTwo");
        string extendedCode = builder.GetExtendedCodetext();

        // Create a barcode generator for QR type using the extended code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, extendedCode))
        {
            // Set the QR encode mode to Extended to include the ECI segment.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Extended;

            // Save the generated QR code as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the PNG file was saved.
        Console.WriteLine($"Extended QR code saved to: {outputPath}");
    }
}