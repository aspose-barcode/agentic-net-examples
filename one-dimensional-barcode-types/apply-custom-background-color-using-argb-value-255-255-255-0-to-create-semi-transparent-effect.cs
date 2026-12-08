// Title: Apply Semi‑Transparent Background Color to QR Code Barcode
// Description: Demonstrates how to set a custom ARGB background color on a QR code using Aspose.BarCode, producing a semi‑transparent PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to customize barcode appearance. Typical use cases include branding, UI integration, and visual emphasis where developers need to modify background colors, transparency, or other visual properties of generated barcodes.
// Prompt: Apply a custom background color using ARGB value (255,255,255,0) to create a semi‑transparent effect.
// Tags: qr, background-color, png, barcodelibrary

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates applying a semi‑transparent background color to a QR code barcode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a QR code with a custom ARGB background and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the output image
        string outputFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Define the full path for the generated barcode image
        string outputPath = Path.Combine(outputFolder, "barcode.png");

        // Initialize the barcode generator for a QR code with sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample Text"))
        {
            // Set a semi‑transparent background color (ARGB: 255,255,255,0)
            generator.Parameters.BackColor = Color.FromArgb(255, 255, 255, 0);

            // Set the barcode (foreground) color to black
            generator.Parameters.Barcode.BarColor = Color.Black;

            // Save the barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine("Barcode generated at: " + outputPath);
    }
}