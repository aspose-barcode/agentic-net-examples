// Title: Generate a QR Code with a square aspect ratio
// Description: Demonstrates creating a QR Code barcode using Aspose.BarCode and forcing a 1:1 aspect ratio for consistent square sizing.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure QR Code parameters such as X‑Dimension and aspect ratio. It uses the BarcodeGenerator class with EncodeTypes.QR to produce PNG images, a common task for developers needing scannable QR codes in web or desktop applications.
// Prompt: Generate QR Code barcode and set aspect ratio to square for consistent sizing.
// Tags: qr code, barcode generation, aspect ratio, square, aspose.barcode, png, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR Code barcode with a square aspect ratio using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a temporary output folder, generates the QR Code, saves it as PNG, and writes the file path to the console.
    /// </summary>
    static void Main()
    {
        // Define a unique temporary output directory
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeQrDemo_" + Guid.NewGuid().ToString("N"));
        // Ensure the directory exists
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "QrSquare.png");
        // Text to encode in the QR Code
        string codeText = "AsposeQRCode";

        // Initialize the barcode generator for QR type with the specified text
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Set the size of each QR module (pixel dimension)
            gen.Parameters.Barcode.XDimension.Pixels = 4;
            // Force a square aspect ratio (1:1) for consistent sizing
            gen.Parameters.Barcode.QR.AspectRatio = 1;
            // Save the generated barcode as a PNG image
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR Code image was saved
        Console.WriteLine("QR Code saved to: " + outputPath);
    }
}