// Title: Generate QR Code and Save as PNG using Aspose.BarCode
// Description: This example creates a QR Code barcode from an alphanumeric string and writes it to a PNG image file.
// Category-Description: Demonstrates basic barcode generation with Aspose.BarCode, focusing on QR Code creation. It uses the BarcodeGenerator class with EncodeTypes.QR, configures QR-specific parameters such as EncodeMode and ECIEncoding, and saves the result with BarCodeImageFormat. Developers commonly use this pattern to embed QR codes in reports, web pages, or documents.
// Prompt: Generate a QR Code barcode from alphanumeric text and save as PNG image file.
// Tags: qr code,barcode generation,output png,aspose.barcode,encode types,eciencoding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR Code barcode from text and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the QR Code and writes it to a temporary PNG file.
    /// </summary>
    static void Main()
    {
        // Text to encode in the QR Code
        string codeText = "Hello World 123";

        // Build a path in the system's temporary folder for the output image
        string outputPath = Path.Combine(Path.GetTempPath(), "qr_code.png");

        // Create a BarcodeGenerator for QR encoding with the specified text
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Configure QR-specific settings: use ECI mode for Unicode/alphanumeric text
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Optional: set the size of each QR module (pixel dimension)
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Save the generated barcode as a PNG image to the output path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR Code image was saved
        Console.WriteLine($"QR Code saved to: {outputPath}");
    }
}