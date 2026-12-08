// Title: Generate QR Code with Fallback Encoding Mode
// Description: Demonstrates generating a QR Code barcode and switching to binary encoding when automatic mode fails.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to create QR Code barcodes using the BarcodeGenerator class. It covers automatic encoding selection, error handling, and a manual fallback to QREncodeMode.Binary for cases where the default auto mode cannot encode the provided text. Developers working with QR Code generation, especially when handling Unicode or special characters, can use this pattern to ensure reliable barcode creation.
// Prompt: Generate a QR Code barcode and provide fallback encoding mode when auto selection fails.
// Tags: qr code, barcode generation, fallback, encoding mode, png, aspose.barcode, csharp

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a QR Code barcode and uses a fallback encoding mode if auto selection fails.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates QR Code and saves to PNG file.
    /// </summary>
    static void Main()
    {
        // Define output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Set output file path and the text to encode
        string outputPath = Path.Combine(outputDir, "qr_fallback.png");
        string codeText = "Sample QR 🚀";

        // Attempt to generate QR Code using default Auto mode
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            try
            {
                // Save barcode image in PNG format
                generator.Save(outputPath, BarCodeImageFormat.Png);
                Console.WriteLine($"QR code generated successfully at '{outputPath}' using Auto mode.");
            }
            catch (Exception ex)
            {
                // Auto mode failed – log the error and switch to Binary mode
                Console.WriteLine($"Auto mode failed: {ex.Message}");
                using (var fallbackGen = new BarcodeGenerator(EncodeTypes.QR))
                {
                    // Configure fallback generator to use Binary encoding
                    fallbackGen.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Binary;
                    // Convert the text to UTF-8 bytes for binary encoding
                    byte[] bytes = Encoding.UTF8.GetBytes(codeText);
                    fallbackGen.SetCodeText(bytes);
                    // Save the fallback barcode image
                    fallbackGen.Save(outputPath, BarCodeImageFormat.Png);
                    Console.WriteLine($"QR code generated with fallback Binary mode at '{outputPath}'.");
                }
            }
        }
    }
}