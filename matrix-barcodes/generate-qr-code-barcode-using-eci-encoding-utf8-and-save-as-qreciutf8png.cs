// Title: Generate QR Code with UTF-8 ECI Encoding
// Description: Demonstrates creating a QR Code barcode using ECI UTF-8 encoding and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to configure QR Code parameters such as EncodeMode and ECIEncoding. It uses the BarcodeGenerator class with EncodeTypes.QR, illustrating typical use cases like encoding multilingual text. Developers often need to generate QR codes with specific character sets for international applications, and this snippet provides a concise reference.
/// Prompt: Generate a QR Code barcode using ECI encoding UTF8 and save as QrEciUtf8.png.
/// Tags: qr code, eci encoding, utf8, png, aspose.barcode, barcode generation

using System;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR Code barcode with UTF-8 ECI encoding and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a BarcodeGenerator, sets QR encoding mode to ECI with UTF-8, and saves the image.
    /// </summary>
    static void Main()
    {
        // Output file name for the generated QR code image
        string outputPath = "QrEciUtf8.png";

        // Text to encode; includes Unicode characters to demonstrate UTF-8 handling
        string codeText = "Hello, 世界";

        // Initialize the barcode generator for QR code with the specified text
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Set QR encode mode to ECI to enable extended character set support
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;

            // Specify UTF-8 as the ECI encoding for the QR code
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated QR code as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output confirmation to the console
        Console.WriteLine($"QR Code saved to {outputPath}");
    }
}