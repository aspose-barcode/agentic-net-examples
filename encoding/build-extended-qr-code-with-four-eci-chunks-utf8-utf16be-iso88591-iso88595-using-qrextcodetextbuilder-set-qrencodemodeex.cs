// Title: Generate an extended QR code with multiple ECI segments
// Description: Demonstrates how to create a QR code containing four different ECI encoded text chunks (UTF‑8, UTF‑16BE, ISO‑8859‑1, ISO‑8859‑5) and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode QR code generation category. It shows the use of QrExtCodetextBuilder to compose extended QR code data, the QREncodeMode.Extended setting to enable ECI support, and the BarcodeGenerator class to render the barcode. Developers working with multilingual QR codes or needing to embed data in various character sets will find these APIs useful for creating compliant QR symbols.
// Prompt: Build an extended QR code with four ECI chunks (UTF8, UTF16BE, ISO-8859-1, ISO-8859-5) using QrExtCodetextBuilder, set QREncodeMode.Extended, save PNG.
// Tags: qr code, eci, extended mode, png, aspose.barcode, barcode generation, multibyte encoding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that creates an extended QR code containing multiple ECI-encoded text segments
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the extended QR code text, configures the generator, and writes the PNG file.
    /// </summary>
    static void Main()
    {
        // Initialize a builder for extended QR code text with ECI (Extended Channel Interpretation) segments
        QrExtCodetextBuilder builder = new QrExtCodetextBuilder();

        // Add four different ECI-encoded text chunks
        builder.AddECICodetext(ECIEncodings.UTF8, "Hello UTF8");
        builder.AddECICodetext(ECIEncodings.UTF16BE, "Hello UTF16BE");
        builder.AddECICodetext(ECIEncodings.ISO_8859_1, "Hello ISO-8859-1");
        builder.AddECICodetext(ECIEncodings.ISO_8859_5, "Hello ISO-8859-5");

        // Retrieve the combined extended codetext string
        string extendedText = builder.GetExtendedCodetext();

        // Determine the output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ExtendedQR.png");

        // Create a QR barcode generator with the extended text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, extendedText))
        {
            // Enable the Extended QR encode mode to support ECI segments
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Extended;

            // Save the generated QR code as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Extended QR code saved to: {outputPath}");
    }
}