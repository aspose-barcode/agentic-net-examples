// Title: Generate QR Code and Thumbnail Preview
// Description: Demonstrates creating a QR Code barcode image and a reduced‑size thumbnail for quick preview.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use BarcodeGenerator with EncodeTypes.QR, configure barcode parameters, save the full‑size image, and create a scaled‑down preview using Aspose.Drawing. Typical use cases include generating QR codes for URLs and providing thumbnail previews in web or mobile applications. Developers often need to produce both high‑resolution barcodes for printing and low‑resolution thumbnails for UI display.
// Prompt: Generate QR Code barcode and create a thumbnail version with reduced dimensions for preview.
// Tags: qr code, barcode generation, thumbnail, preview, aspose.barcode, aspose.drawing, png, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a QR Code barcode, saves the full‑size image,
/// creates a smaller thumbnail for preview, and writes the output paths to the console.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define and create the output directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build full file paths for the original QR code and its thumbnail.
        string fullPath = Path.Combine(outputDir, "qr_full.png");
        string thumbPath = Path.Combine(outputDir, "qr_thumbnail.png");

        // Initialize the barcode generator for a QR code containing the target URL.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        {
            // Set the module size (X‑dimension) in pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the high‑resolution QR code image to disk.
            generator.Save(fullPath, BarCodeImageFormat.Png);

            // Generate a Bitmap object of the QR code for further processing.
            using (Bitmap originalBmp = generator.GenerateBarCodeImage())
            {
                // Calculate thumbnail dimensions (1/4 of the original size, minimum 1 pixel).
                int thumbWidth = Math.Max(originalBmp.Width / 4, 1);
                int thumbHeight = Math.Max(originalBmp.Height / 4, 1);

                // Create a new bitmap to hold the scaled‑down thumbnail.
                using (Bitmap thumbBmp = new Bitmap(thumbWidth, thumbHeight))
                {
                    // Draw the original image onto the thumbnail bitmap using high‑quality scaling.
                    using (Graphics graphics = Graphics.FromImage(thumbBmp))
                    {
                        graphics.DrawImage(originalBmp, new Rectangle(0, 0, thumbWidth, thumbHeight));
                    }

                    // Save the thumbnail image to disk in PNG format.
                    thumbBmp.Save(thumbPath, ImageFormat.Png);
                }
            }
        }

        // Inform the user where the files have been saved.
        Console.WriteLine($"QR code saved to {fullPath}");
        Console.WriteLine($"Thumbnail saved to {thumbPath}");
    }
}