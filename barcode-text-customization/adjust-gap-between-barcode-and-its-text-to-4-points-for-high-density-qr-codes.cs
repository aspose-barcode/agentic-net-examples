// Title: Adjust Gap Between QR Code and Text for High‑Density QR Codes
// Description: Demonstrates how to set a 4‑point gap between a QR code and its accompanying text, useful when generating high‑density QR codes.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating barcode appearance customization. It uses BarcodeGenerator, EncodeTypes, and CodeTextParameters to control text placement and spacing. Developers often need to fine‑tune visual layout of barcodes for print or UI rendering, especially for dense QR codes where readability and aesthetics matter.
// Prompt: Adjust the gap between barcode and its text to 4 points for high‑density QR codes.
// Tags: qr code, gap, text spacing, high density, barcode generation, aspose.barcode, png output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates adjusting the gap between a QR code and its text for high‑density QR codes.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a high‑density QR code with a 4‑point gap between the barcode and its text, then saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Prepare output directory in the system temporary folder
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define the full path for the generated PNG image
        string outputPath = Path.Combine(outputDir, "HighDensityQR.png");

        // Sample high‑density QR code data (a long URL)
        string codeText = "https://www.example.com/this/is/a/very/long/url/that/creates/a/high-density-qr-code-for-demonstration";

        // Initialize the barcode generator for QR code with the provided text
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Place the human‑readable text below the QR code
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Set the gap between the QR code and its text to 4 points
            generator.Parameters.Barcode.CodeTextParameters.Space.Point = 4f;

            // Increase module density by reducing the X dimension (size of a single QR module)
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Save the generated QR code as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR code image was saved
        Console.WriteLine($"QR code saved to: {outputPath}");
    }
}