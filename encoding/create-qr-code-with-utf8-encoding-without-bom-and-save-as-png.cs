// Title: Create QR Code with UTF-8 Encoding (No BOM) and Save as PNG
// Description: Demonstrates generating a QR Code using Aspose.BarCode with UTF‑8 encoding without a byte order mark and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure QR Code parameters such as ECI encoding and custom text encoding. It shows the use of BarcodeGenerator, EncodeTypes, QREncodeMode, and ECIEncodings classes to produce QR symbols, a common task for developers needing to embed multilingual data in barcodes and export them as image files.
// Prompt: Create a QR Code with UTF-8 encoding without BOM and save as PNG.
// Tags: qr code, utf-8, png, aspose.barcode, barcode generation

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a QR Code with UTF‑8 encoding (no BOM) and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the QR Code and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name and full path
        string fileName = "qr_utf8.png";
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), fileName);

        // Ensure the target directory exists
        string? dir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }

        // Create a QR code generator for the QR symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.QR))
        {
            // Configure QR code to use ECI mode with UTF‑8 encoding
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Set the text to encode, using UTF‑8 encoding without a BOM
            string codeText = "Sample UTF-8 text: こんにちは";
            generator.SetCodeText(codeText, new UTF8Encoding(false));

            // Save the generated QR code as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"QR code saved to: {outputPath}");
    }
}