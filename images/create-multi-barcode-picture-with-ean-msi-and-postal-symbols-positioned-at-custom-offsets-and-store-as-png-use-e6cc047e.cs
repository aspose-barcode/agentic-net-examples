// Title: Create a multi‑barcode image with EAN13, MSI, and Postnet symbols
// Description: Generates three different barcodes, composes them onto a single bitmap, and saves the result as a PNG file.
// Category-Description: This example demonstrates Aspose.BarCode generation combined with Aspose.Drawing bitmap composition. It shows how to create individual barcode images (EAN13, MSI, Postnet), arrange them on a custom canvas, and export the combined picture. Developers working with barcode rendering, image processing, or custom layout generation often need to merge multiple barcodes into one image for printing or digital distribution.
// Prompt: Create a multi‑barcode picture with EAN, MSI, and postal symbols positioned at custom offsets and store as PNG. Use a compatible local bitmap-composition backend.
// Tags: barcode symbology, generation, composition, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates how to generate multiple barcodes, combine them on a single canvas,
/// and save the result as a PNG image using Aspose.BarCode and Aspose.Drawing.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates EAN13, MSI, and Postnet barcodes,
    /// draws them onto a bitmap with custom offsets, and writes the final image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MultiBarcode.png");

        // Initialize barcode generators for each required symbology.
        using (var eanGenerator = new BarcodeGenerator(EncodeTypes.EAN13, "123456789012"))
        using (var msiGenerator = new BarcodeGenerator(EncodeTypes.MSI, "123456"))
        using (var postnetGenerator = new BarcodeGenerator(EncodeTypes.Postnet, "12345678"))
        {
            // Render each barcode to an individual bitmap.
            using (Bitmap eanBitmap = eanGenerator.GenerateBarCodeImage())
            using (Bitmap msiBitmap = msiGenerator.GenerateBarCodeImage())
            using (Bitmap postnetBitmap = postnetGenerator.GenerateBarCodeImage())
            {
                // Calculate a canvas size that can contain all three barcodes with padding.
                int canvasWidth = Math.Max(eanBitmap.Width, Math.Max(msiBitmap.Width, postnetBitmap.Width)) + 20;
                int canvasHeight = eanBitmap.Height + msiBitmap.Height + postnetBitmap.Height + 40;

                // Create a blank canvas and obtain a graphics object for drawing.
                using (Bitmap canvas = new Bitmap(canvasWidth, canvasHeight))
                using (Graphics graphics = Graphics.FromImage(canvas))
                {
                    // Fill the canvas background with white to ensure a clean image.
                    graphics.Clear(Color.White);

                    // Define custom X/Y offsets for each barcode on the canvas.
                    int eanX = 10;
                    int eanY = 10;

                    int msiX = 10;
                    int msiY = eanY + eanBitmap.Height + 10;

                    int postnetX = 10;
                    int postnetY = msiY + msiBitmap.Height + 10;

                    // Draw each barcode bitmap onto the canvas at its designated position.
                    graphics.DrawImage(eanBitmap, eanX, eanY);
                    graphics.DrawImage(msiBitmap, msiX, msiY);
                    graphics.DrawImage(postnetBitmap, postnetX, postnetY);

                    // Save the composed image as a PNG file.
                    canvas.Save(outputPath, ImageFormat.Png);
                }
            }
        }

        // Inform the user where the image has been saved.
        Console.WriteLine($"Multi-barcode image saved to: {outputPath}");
    }
}