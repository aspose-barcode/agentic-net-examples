// Title: Generate Extended QR Code with Multiple ECI Encodings
// Description: Demonstrates creating a QR code that contains three ECI segments (UTF‑8, UTF‑16BE, ISO‑8859‑5) using Aspose.BarCode's QrExtCodetextBuilder and saving it as a PNG image.
// Category-Description: This example belongs to the QR code generation category of Aspose.BarCode, focusing on extended mode and ECI (Extended Channel Interpretation) support. It showcases the use of EncodeTypes.QR, QrExtCodetextBuilder, and QREncodeMode.Extended to embed multilingual data in a single QR symbol—common when developers need to encode text in different character sets within one barcode.
// Prompt: Build an extended QR code with three ECI chunks (UTF8, UTF16BE, ISO-8859-5) using QrExtCodetextBuilder, set QREncodeMode.Extended, save PNG.
// Tags: qr code, extended mode, eci, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an extended QR code containing multiple ECI encoded text segments.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that builds the extended QR code text, configures the generator, and saves the image.
    /// </summary>
    static void Main()
    {
        // Build extended QR code text with three different ECI encodings
        QrExtCodetextBuilder builder = new QrExtCodetextBuilder();
        builder.AddECICodetext(ECIEncodings.UTF8, "Hello UTF8");
        builder.AddECICodetext(ECIEncodings.UTF16BE, "Привет UTF16BE");
        builder.AddECICodetext(ECIEncodings.ISO_8859_5, "Привет ISO-8859-5");

        // Retrieve the combined extended codetext
        string extendedText = builder.GetExtendedCodetext();

        // Initialize the barcode generator for QR code with the extended text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, extendedText))
        {
            // Set QR code to Extended mode to support multiple ECI segments
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Extended;

            // Optional: define the size of each QR module (pixel dimension)
            generator.Parameters.Barcode.XDimension.Pixels = 8f;

            // Determine output file path in the current directory
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "extended_qr.png");

            // Save the generated QR code as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
            Console.WriteLine($"Extended QR code saved to: {outputPath}");
        }
    }
}