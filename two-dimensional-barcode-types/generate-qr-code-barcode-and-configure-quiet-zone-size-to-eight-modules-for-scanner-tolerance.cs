// Title: Generate QR Code with Custom Quiet Zone
// Description: Demonstrates how to create a QR Code barcode and set an eight‑module quiet zone to improve scanner tolerance.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and barcode parameter settings such as XDimension and Padding. Typical use cases include creating QR codes with specific quiet‑zone requirements for reliable scanning in mobile or industrial applications. Developers often need to adjust module size and padding to meet scanner specifications, and this snippet shows the standard approach.
// Prompt: Generate QR Code barcode and configure quiet zone size to eight modules for scanner tolerance.
// Tags: qr code, quiet zone, barcode generation, aspose.barcode, png output, xdimension, padding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a QR Code image with an eight‑module quiet zone.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a QR Code, configures module size and quiet zone padding, then saves the image.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "QrCode_QuietZone8.png");

        // Initialize the barcode generator for QR Code with sample text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Code"))
        {
            // Set the size of a single module (XDimension) to 4 points.
            generator.Parameters.Barcode.XDimension.Point = 4f;

            // Compute quiet zone size: 8 modules multiplied by the module size.
            float quietZone = generator.Parameters.Barcode.XDimension.Point * 8f;

            // Apply the calculated quiet zone to all four sides via padding.
            generator.Parameters.Barcode.Padding.Left.Point = quietZone;
            generator.Parameters.Barcode.Padding.Right.Point = quietZone;
            generator.Parameters.Barcode.Padding.Top.Point = quietZone;
            generator.Parameters.Barcode.Padding.Bottom.Point = quietZone;

            // Save the generated QR Code as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved.
        Console.WriteLine($"QR Code with 8-module quiet zone saved to: {outputPath}");
    }
}