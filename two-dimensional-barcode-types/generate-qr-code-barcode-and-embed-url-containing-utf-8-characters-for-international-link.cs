// Title: Generate QR Code with UTF‑8 URL using Aspose.BarCode
// Description: Demonstrates creating a QR Code that encodes a URL containing Unicode characters and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.QR to produce QR Code barcodes. It covers setting barcode dimensions, encoding text with UTF‑8 (automatically adding ECI), and exporting the result to a PNG file. Developers working with international links or multilingual data often need to embed such URLs in QR Codes for web, marketing, or mobile applications.
// Prompt: Generate QR Code barcode and embed a URL containing UTF‑8 characters for international link.
// Tags: qr code, utf-8, barcode generation, png, aspose.barcode, encode types

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a QR Code encoding a Unicode URL and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the QR Code and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define a URL that includes UTF‑8 (Unicode) characters.
        string url = "https://例子.测试/路径?参数=值";

        // Determine a temporary file path for the generated PNG image.
        string outputPath = Path.Combine(Path.GetTempPath(), "QrCodeUtf8.png");

        // Create a BarcodeGenerator configured for QR Code symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR))
        {
            // Set the size of each QR module (pixel dimension).
            generator.Parameters.Barcode.XDimension.Pixels = 8f;

            // Encode the URL using UTF‑8; the library adds the appropriate ECI automatically.
            generator.SetCodeText(url, Encoding.UTF8);

            // Save the generated QR Code image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved QR Code image.
        Console.WriteLine($"QR Code saved to: {outputPath}");
    }
}