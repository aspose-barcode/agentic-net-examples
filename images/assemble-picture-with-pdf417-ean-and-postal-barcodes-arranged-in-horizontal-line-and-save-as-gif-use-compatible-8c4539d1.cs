// Title: Composite GIF with PDF417, EAN13, and Postnet barcodes
// Description: Demonstrates generating PDF417, EAN13, and Postnet barcodes, arranging them side‑by‑side, and saving the combined image as a GIF file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and image composition category. It showcases the BarcodeGenerator class for creating barcode bitmaps, the Aspose.Drawing graphics API for composing multiple images, and saving the result in a common raster format. Developers often need to combine several barcodes into a single printable asset such as a shipping label or receipt.
// Prompt: Assemble a picture with PDF417, EAN, and postal barcodes arranged in a horizontal line and save as GIF. Use a compatible local bitmap‑composition backend.
// Tags: pdf417, ean13, postnet, barcode generation, composite image, gif, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates PDF417, EAN13, and Postnet barcodes, composes them horizontally, and saves the result as a GIF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates individual barcode bitmaps, merges them, and writes the composite GIF to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the composite GIF
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CompositeBarcode.gif");

        // -------------------- Generate PDF417 barcode bitmap --------------------
        Bitmap pdf417Bitmap;
        using (var pdfGenerator = new BarcodeGenerator(EncodeTypes.Pdf417, "PDF417 Sample"))
        {
            // Set module size (X dimension) in pixels
            pdfGenerator.Parameters.Barcode.XDimension.Pixels = 2f;
            // Generate the barcode image and clone it to keep a separate bitmap instance
            pdf417Bitmap = (Bitmap)pdfGenerator.GenerateBarCodeImage().Clone();
        }

        // -------------------- Generate EAN13 barcode bitmap --------------------
        Bitmap ean13Bitmap;
        using (var eanGenerator = new BarcodeGenerator(EncodeTypes.EAN13, "1234567890128"))
        {
            eanGenerator.Parameters.Barcode.XDimension.Pixels = 2f;
            ean13Bitmap = (Bitmap)eanGenerator.GenerateBarCodeImage().Clone();
        }

        // -------------------- Generate Postnet (postal) barcode bitmap --------------------
        Bitmap postnetBitmap;
        using (var postnetGenerator = new BarcodeGenerator(EncodeTypes.Postnet, "12345678"))
        {
            postnetGenerator.Parameters.Barcode.XDimension.Pixels = 2f;
            postnetBitmap = (Bitmap)postnetGenerator.GenerateBarCodeImage().Clone();
        }

        // -------------------- Calculate composite image dimensions --------------------
        int spacing = 10; // Pixels between each barcode
        int totalWidth = pdf417Bitmap.Width + ean13Bitmap.Width + postnetBitmap.Width + spacing * 2;
        int maxHeight = Math.Max(pdf417Bitmap.Height, Math.Max(ean13Bitmap.Height, postnetBitmap.Height));

        // -------------------- Create composite bitmap and draw individual barcodes --------------------
        using (var compositeBitmap = new Bitmap(totalWidth, maxHeight))
        {
            using (var graphics = Graphics.FromImage(compositeBitmap))
            {
                // Fill background with white
                graphics.Clear(Color.White);

                int offsetX = 0;

                // Draw PDF417 barcode centered vertically
                graphics.DrawImage(pdf417Bitmap, offsetX, (maxHeight - pdf417Bitmap.Height) / 2);
                offsetX += pdf417Bitmap.Width + spacing;

                // Draw EAN13 barcode centered vertically
                graphics.DrawImage(ean13Bitmap, offsetX, (maxHeight - ean13Bitmap.Height) / 2);
                offsetX += ean13Bitmap.Width + spacing;

                // Draw Postnet barcode centered vertically
                graphics.DrawImage(postnetBitmap, offsetX, (maxHeight - postnetBitmap.Height) / 2);
            }

            // Save the composed image as a GIF file
            compositeBitmap.Save(outputPath, ImageFormat.Gif);
        }

        // -------------------- Clean up individual barcode bitmaps --------------------
        pdf417Bitmap.Dispose();
        ean13Bitmap.Dispose();
        postnetBitmap.Dispose();

        Console.WriteLine($"Composite barcode image saved to: {outputPath}");
    }
}