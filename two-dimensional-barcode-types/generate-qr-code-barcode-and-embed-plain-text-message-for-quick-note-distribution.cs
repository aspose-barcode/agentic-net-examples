// Title: Generate QR Code with Embedded Plain Text Message
// Description: Demonstrates how to create a QR Code barcode containing a plain‑text note and save it as a PNG image.
// Category-Description: Shows Aspose.BarCode QR code generation, covering BarcodeGenerator, EncodeTypes, QRErrorLevel, and image export. Useful for developers needing quick note distribution, contact sharing, or URL encoding. This example belongs to the barcode creation and image rendering category, illustrating typical setup, parameter tuning, and file output.
// Prompt: Generate QR Code barcode and embed plain text message for quick note distribution.
// Tags: qr code, barcode generation, plain text, png, aspose.barcode, aspose.drawing, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a QR Code containing a plain‑text message
/// and saves it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Creates an output folder, generates the QR Code, and writes the file path to the console.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary output folder
        string outputDir = Path.Combine(Path.GetTempPath(), "QrDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define the full path for the PNG image to be saved
        string outputPath = Path.Combine(outputDir, "QuickNoteQr.png");

        // Plain text message that will be encoded into the QR Code
        string message = "Quick note: meeting at 10am tomorrow.";

        // Initialize the barcode generator for QR encoding with the message
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, message))
        {
            // Optional: set QR error correction level to improve scan reliability
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

            // Display the human‑readable text below the QR symbol
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Increase module size (pixel dimension) for better readability
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Save the generated QR Code as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the generated QR Code image
        Console.WriteLine("QR Code generated at:");
        Console.WriteLine(outputPath);
    }
}