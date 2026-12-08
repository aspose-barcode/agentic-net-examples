// Title: Generate QR Code with Custom URL
// Description: Demonstrates how to create a QR code image that encodes a custom URL using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.QR to produce QR code images. It shows how to set the codetext (the data encoded in the barcode) and save the result in PNG format. Developers working with barcode creation often need to generate QR codes for URLs, product links, or other data, and this snippet provides a quick reference for that common scenario.
// Prompt: Replace displayed text of a QR code with a custom URL by setting CodetextParameters.Text.
// Tags: qr, barcode, generation, png, aspose.barcode, url, codetext

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR code that encodes a custom URL and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a QR code with the specified URL and writes the image to a temporary file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary directory
        string outputPath = Path.Combine(Path.GetTempPath(), "qr_custom_url.png");

        // Initialize the barcode generator for QR type with the desired URL as codetext
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        {
            // Save the generated QR code as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR code image has been saved
        Console.WriteLine($"QR code saved to: {outputPath}");
    }
}