// Title: Generate QR Code with Mixed ECI Segments in Extended Mode
// Description: Demonstrates creating a QR code in Extended mode using Aspose.BarCode, combining UTF‑8 and Windows‑1251 encoded segments and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on QR code creation with advanced encoding options. It showcases the use of QrExtCodetextBuilder to construct extended code texts containing multiple ECI (Extended Channel Interpretation) segments, the QREncodeMode.Extended setting, and the BarcodeGenerator class. Developers working with multilingual QR codes or needing precise control over encoding will find these patterns useful for generating compliant barcodes.
// Prompt: Generate a QR code in Extended mode with mixed ECI chunks from QrExtCodetextBuilder, save as PNG.
// Tags: qr code, extended mode, eci, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR code with mixed ECI segments in Extended mode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds an extended QR code text with UTF‑8 and Windows‑1251 ECI segments, generates the barcode, and writes it to a temporary PNG file.
    /// </summary>
    static void Main()
    {
        // Determine the output file path in the system's temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "qr_extended.png");

        // Build extended code text containing mixed ECI (UTF‑8 and Windows‑1251) and a plain segment.
        QrExtCodetextBuilder builder = new QrExtCodetextBuilder();
        builder.AddECICodetext(ECIEncodings.UTF8, "Hello ");
        builder.AddECICodetext(ECIEncodings.Win1251, "Привет");
        builder.AddPlainCodetext("Plain text");
        string extendedText = builder.GetExtendedCodetext();

        // Initialize the barcode generator for QR symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR))
        {
            // Set QR encoding mode to Extended to support mixed ECI segments.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Extended;

            // Assign the previously built extended code text to the generator.
            generator.CodeText = extendedText;

            // Optional: set a human‑readable display text for the 2D barcode.
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "Mixed ECI QR";

            // Save the generated QR code as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR code image has been saved.
        Console.WriteLine($"QR code saved to: {outputPath}");
    }
}