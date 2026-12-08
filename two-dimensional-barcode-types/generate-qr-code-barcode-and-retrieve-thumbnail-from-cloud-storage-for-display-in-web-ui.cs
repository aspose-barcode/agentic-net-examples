// Title: Generate QR Code and Create Thumbnail for Web UI
// Description: Demonstrates how to generate a QR Code barcode, save it as a PNG file, and produce a 100x100 thumbnail image suitable for display in a web interface.
// Category-Description: This example belongs to the Aspose.BarCode generation and image manipulation category. It showcases the use of BarcodeGenerator (Aspose.BarCode.Generation) to create QR Code barcodes, and Aspose.Drawing to load the generated image and produce a thumbnail. Developers commonly need to generate barcodes on the fly and provide scaled-down previews for UI components, dashboards, or reports. The pattern illustrated here is typical for web applications that require dynamic barcode creation and quick visual representation without heavy client-side processing.
/// Prompt: Generate QR Code barcode and retrieve thumbnail from cloud storage for display in web UI.
/// Tags: qr code, barcode generation, thumbnail, image processing, aspose.barcode, aspose.drawing, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a QR Code barcode, saves it, and generates a thumbnail image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates a QR Code, saves it as PNG, creates a 100x100 thumbnail, and outputs file locations.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Define temporary output directory and file paths
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);
        string qrPath = Path.Combine(outputDir, "qr.png");
        string thumbPath = Path.Combine(outputDir, "qr_thumb.png");

        // --------------------------------------------------------------------
        // Generate QR Code barcode and save as PNG
        // --------------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        {
            // Set module size (pixel dimension) for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            // Use high error correction level to improve scan reliability
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;
            // Save the generated barcode image
            generator.Save(qrPath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Verify that the QR code image was created successfully
        // --------------------------------------------------------------------
        if (!File.Exists(qrPath))
        {
            Console.WriteLine("Failed to generate QR code image.");
            return;
        }

        // --------------------------------------------------------------------
        // Load the generated QR code image and create a 100x100 thumbnail
        // --------------------------------------------------------------------
        using (Bitmap original = new Bitmap(qrPath))
        {
            // Generate a thumbnail image from the original bitmap
            using (Image thumb = original.GetThumbnailImage(100, 100, null, IntPtr.Zero))
            {
                // Convert the thumbnail to a Bitmap for saving
                using (Bitmap thumbBitmap = new Bitmap(thumb))
                {
                    // Save the thumbnail as PNG
                    thumbBitmap.Save(thumbPath, ImageFormat.Png);
                }
            }
        }

        // --------------------------------------------------------------------
        // Output the locations of the generated files
        // --------------------------------------------------------------------
        Console.WriteLine("QR code saved to: " + qrPath);
        Console.WriteLine("Thumbnail saved to: " + thumbPath);
    }
}