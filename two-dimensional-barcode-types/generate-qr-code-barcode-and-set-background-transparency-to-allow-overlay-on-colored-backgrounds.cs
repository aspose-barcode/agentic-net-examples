// Title: Generate QR Code with Transparent Background
// Description: Demonstrates creating a QR Code barcode and setting its background to fully transparent so it can be overlaid on colored surfaces.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure visual properties such as module size and background transparency using the BarcodeGenerator class. Typical use cases include embedding QR codes on UI elements with custom backgrounds or creating composite images. Developers often need to adjust XDimension, BackColor, and choose image formats that support alpha channels.
// Prompt: Generate QR Code barcode and set background transparency to allow overlay on colored backgrounds.
// Tags: qr code, barcode generation, background transparency, png, aspose.barcode, aspnet, image processing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a QR Code barcode with a transparent background using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a temporary folder, generates the QR code, saves it as a PNG with transparency, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Determine output directory in the system temp folder and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "qr_transparent.png");

        // Initialize the barcode generator for QR code with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello World"))
        {
            // Set the size of each QR module (pixel dimension)
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Make the background fully transparent (alpha = 0)
            generator.Parameters.BackColor = Color.FromArgb(0, 255, 255, 255);

            // Save the barcode as PNG, which supports alpha transparency
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved image
        Console.WriteLine($"QR code saved to: {outputPath}");
    }
}