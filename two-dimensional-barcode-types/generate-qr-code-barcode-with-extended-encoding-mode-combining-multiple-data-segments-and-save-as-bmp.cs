// Title: Generate QR Code with Extended Encoding and Save as BMP
// Description: Demonstrates creating a QR Code barcode using the Extended encoding mode, combining plain and ECI data segments, and saving the result as a BMP image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on QR Code creation with advanced encoding options. It showcases the use of BarcodeGenerator, QrExtCodetextBuilder, and related QR encoding settings (QREncodeMode.Extended). Developers often need to embed multiple data types (e.g., plain text and different character sets) within a single QR Code, and this pattern illustrates the typical workflow for such scenarios.
// Prompt: Generate a QR Code barcode with Extended encoding mode combining multiple data segments and save as BMP.
// Tags: qr code, extended encoding, bmp, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a QR Code using Extended encoding mode,
/// combines plain and ECI data segments, and saves the barcode as a BMP file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting BMP image
        string outputPath = Path.Combine(outputDir, "QrExtended.bmp");

        // Build extended codetext with multiple data segments
        QrExtCodetextBuilder builder = new QrExtCodetextBuilder();
        builder.AddPlainCodetext("Hello"); // Plain ASCII segment
        builder.AddECICodetext(ECIEncodings.ISO_8859_1, "World"); // ECI segment with ISO-8859-1 encoding

        // Create a barcode generator for QR Code
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR))
        {
            // Enable Extended encoding mode to allow mixed data segments
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Extended;

            // Assign the combined extended codetext to the generator
            generator.CodeText = builder.GetExtendedCodetext();

            // Save the generated QR Code as a BMP image
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"QR Code saved to: {outputPath}");
    }
}