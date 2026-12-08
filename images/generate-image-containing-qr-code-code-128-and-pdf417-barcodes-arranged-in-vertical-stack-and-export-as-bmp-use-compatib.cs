// Title: Generate combined QR, Code128, and PDF417 barcodes stacked vertically and export as BMP
// Description: Demonstrates creating three different barcode types, stacking them vertically, and saving the composite image as a BMP file.
// Category-Description: This example belongs to the Aspose.BarCode image composition category, showing how to generate individual barcodes with BarcodeGenerator, combine them using Aspose.Drawing graphics, and export to common bitmap formats. Developers working with multiple symbologies often need to merge barcode images for labels, reports, or UI elements, and this snippet illustrates the typical workflow using BarcodeGenerator, Bitmap, Graphics, and ImageFormat classes.
// Prompt: Generate an image containing QR Code, Code 128, and PDF417 barcodes arranged in a vertical stack and export as BMP. Use a compatible local bitmap-composition backend.
// Tags: qr code, code128, pdf417, barcode generation, image composition, bmp export, aspose.barcode, aspose.drawing

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates QR, Code128, and PDF417 barcodes,
/// stacks them vertically, and saves the result as a BMP image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates individual barcode images, composes them,
    /// and writes the combined bitmap to disk.
    /// </summary>
    static void Main()
    {
        // Output file path for the combined bitmap
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CombinedBarcodes.bmp");

        // Define the barcode types and their corresponding data
        var specs = new List<(BaseEncodeType encodeType, string codeText)>
        {
            (EncodeTypes.QR, "https://example.com"),
            (EncodeTypes.Code128, "1234567890"),
            (EncodeTypes.Pdf417, "PDF417 Sample Text")
        };

        // Generate a bitmap for each barcode specification
        var barcodeImages = new List<Bitmap>();
        foreach (var spec in specs)
        {
            using (var generator = new BarcodeGenerator(spec.encodeType, spec.codeText))
            {
                // Create the bitmap image for the current barcode
                Bitmap bmp = generator.GenerateBarCodeImage();
                barcodeImages.Add(bmp);
            }
        }

        // Calculate the dimensions of the final combined image
        int maxWidth = 0;
        int totalHeight = 0;
        int spacing = 10; // Space in pixels between consecutive barcodes

        foreach (var img in barcodeImages)
        {
            if (img.Width > maxWidth) maxWidth = img.Width;
            totalHeight += img.Height + spacing;
        }
        // Remove the trailing spacing after the last barcode
        if (totalHeight > 0) totalHeight -= spacing;

        // Create the final bitmap that will hold all barcodes stacked vertically
        using (var finalBitmap = new Bitmap(maxWidth, totalHeight))
        {
            using (var graphics = Graphics.FromImage(finalBitmap))
            {
                // Fill background with white
                graphics.Clear(Color.White);
                int currentY = 0;

                // Draw each barcode image onto the final bitmap
                foreach (var img in barcodeImages)
                {
                    graphics.DrawImage(img, 0, currentY, img.Width, img.Height);
                    currentY += img.Height + spacing;
                }
            }

            // Save the composed image as a BMP file
            finalBitmap.Save(outputPath, ImageFormat.Bmp);
        }

        // Release resources held by individual barcode bitmaps
        foreach (var img in barcodeImages)
        {
            img.Dispose();
        }

        Console.WriteLine($"Combined barcode image saved to: {outputPath}");
    }
}