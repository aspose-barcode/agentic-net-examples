// Title: Generate QR Code with High Contrast for Accessibility
// Description: Creates a QR Code barcode image using Aspose.BarCode with high error correction and black‑on‑white colors to meet accessibility contrast guidelines.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, demonstrating how to configure QR Code parameters such as error correction level, module size, and foreground/background colors. It showcases the use of BarcodeGenerator, EncodeTypes, QRErrorLevel, and BarCodeImageFormat classes, which developers commonly employ when creating barcodes for printing, web, or mobile applications that require specific visual properties.
// Prompt: Generate QR Code barcode and ensure generated image passes accessibility contrast requirements.
// Tags: qr code, barcode generation, accessibility, contrast, aspose.barcode, png, high error correction

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a QR Code barcode with high contrast colors to satisfy accessibility requirements.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the QR Code image and saves it to the current directory.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_contrast.png");

        // Initialize the barcode generator for a QR Code with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Accessibility contrast test"))
        {
            // Set a high error correction level to improve readability after damage.
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;

            // Configure colors to ensure maximum contrast (black on white).
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;

            // Optionally adjust the size of each QR module (pixel dimension).
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved.
        Console.WriteLine($"QR Code saved to: {outputPath}");
    }
}