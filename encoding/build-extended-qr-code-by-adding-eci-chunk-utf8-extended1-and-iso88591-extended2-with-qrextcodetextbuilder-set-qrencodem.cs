// Title: Generate Extended QR Code with ECI Segments using Aspose.BarCode
// Description: Demonstrates how to create a QR code that contains extended data using ECI (Extended Channel Interpretation) segments, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode QR code generation category. It showcases the use of QrExtCodetextBuilder to embed multiple ECI chunks, configuring QREncodeMode.Extended, and exporting the result as a PNG file. Developers working with QR codes often need to embed data in different character sets, and this pattern illustrates the typical API workflow for such scenarios.
// Prompt: Build an extended QR code by adding ECI chunk "UTF8:Extended1" and "ISO-8859-1:Extended2" with QrExtCodetextBuilder, set QREncodeMode.Extended, save as PNG.
// Tags: qr code, extended, eci, aspose.barcode, png, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an extended QR code containing multiple ECI segments
/// and saves the resulting image as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds the extended QR code text, configures the generator,
    /// and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Build QR code text with two ECI (Extended Channel Interpretation) chunks.
        QrExtCodetextBuilder builder = new QrExtCodetextBuilder();
        builder.AddECICodetext(ECIEncodings.UTF8, "Extended1");          // UTF-8 encoded segment
        builder.AddECICodetext(ECIEncodings.ISO_8859_1, "Extended2");   // ISO-8859-1 encoded segment

        // Determine the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ExtendedQR.png");

        // Initialize the barcode generator with QR symbology and the extended text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, builder.GetExtendedCodetext()))
        {
            // Configure the QR encoder to use the Extended mode, which supports ECI segments.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Extended;

            // Save the generated QR code as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved.
        Console.WriteLine($"Extended QR code saved to: {outputPath}");
    }
}