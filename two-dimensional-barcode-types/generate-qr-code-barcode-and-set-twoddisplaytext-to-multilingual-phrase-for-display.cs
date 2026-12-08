// Title: Generate QR Code with multilingual display text
// Description: Demonstrates creating a QR Code barcode that encodes a multilingual phrase and shows the same phrase as human‑readable text beneath the symbol.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use BarcodeGenerator with EncodeTypes.QR, set UTF‑8 encoded data, and customize TwoDDisplayText for QR codes. Developers commonly need to generate QR codes for internationalized content and display readable text, using classes like BarcodeGenerator, EncodeTypes, and BarCodeImageFormat.
// Prompt: Generate QR Code barcode and set TwoDDisplayText to multilingual phrase for display.
// Tags: qr code, generation, png, aspose.barcode, barcodegenerator

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR Code barcode with multilingual content and displaying the same text under the symbol.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Encodes a multilingual phrase into a QR Code, sets the display text, and saves the image as PNG.
    /// </summary>
    static void Main()
    {
        // Multilingual phrase to encode and display
        string phrase = "Hello, 世界! Привет мир! مرحبا بالعالم!";

        // Prepare output directory in the temporary folder
        string outputDir = Path.Combine(Path.GetTempPath(), "QrDemo");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "qr_multilingual.png");

        // Generate QR Code using Aspose.BarCode
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR))
        {
            // Set the encoded text with UTF-8 encoding to support multilingual characters
            generator.SetCodeText(phrase, Encoding.UTF8);

            // Set the human‑readable text displayed under the barcode
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = phrase;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"QR Code saved to: {outputPath}");
    }
}