// Title: Combine QR Code, PDF417, and EAN-13 Barcodes into a Single PNG Image
// Description: Generates QR, PDF417, and EAN‑13 barcodes, places them at custom coordinates on a canvas, and saves the composite as a PNG file.
// Category-Description: This example demonstrates Aspose.BarCode barcode generation combined with Aspose.Drawing image composition. It shows how to create multiple barcode symbologies, render them to bitmaps, and draw them onto a single image using Graphics. Typical scenarios include generating combined barcode labels for packaging, tickets, or promotional material where several codes must appear together. Developers working with barcode rendering and custom layout will frequently use BarcodeGenerator, Bitmap, and Graphics classes.
// Prompt: Create a single image containing QR Code, PDF417, and EAN barcodes positioned at custom coordinates and save as PNG. Use a compatible local bitmap-composition backend.
// Tags: qr code, pdf417, ean13, barcode generation, image composition, png output, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates how to generate QR, PDF417, and EAN‑13 barcodes,
/// compose them onto a single bitmap at custom positions, and save the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates individual barcode images,
    /// draws them onto a canvas, and writes the combined image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the combined image.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CombinedBarcodes.png");

        // -------------------- Generate QR Code bitmap --------------------
        Bitmap qrBitmap;
        using (var qrGenerator = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        {
            // Set module size (pixel dimension) for the QR code.
            qrGenerator.Parameters.Barcode.XDimension.Pixels = 4f;
            qrBitmap = qrGenerator.GenerateBarCodeImage();
        }

        // -------------------- Generate PDF417 bitmap --------------------
        Bitmap pdf417Bitmap;
        using (var pdf417Generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample PDF417"))
        {
            // Adjust module size and number of rows for PDF417.
            pdf417Generator.Parameters.Barcode.XDimension.Pixels = 2f;
            pdf417Generator.Parameters.Barcode.Pdf417.Rows = 6;
            pdf417Bitmap = pdf417Generator.GenerateBarCodeImage();
        }

        // -------------------- Generate EAN-13 bitmap --------------------
        Bitmap eanBitmap;
        using (var eanGenerator = new BarcodeGenerator(EncodeTypes.EAN13, "123456789012"))
        {
            // Set module size for the EAN-13 barcode.
            eanGenerator.Parameters.Barcode.XDimension.Pixels = 3f;
            eanBitmap = eanGenerator.GenerateBarCodeImage();
        }

        // -------------------- Prepare final canvas --------------------
        // Fixed canvas size; adjust as needed for different layouts.
        int finalWidth = 800;
        int finalHeight = 600;

        using (var finalBitmap = new Bitmap(finalWidth, finalHeight))
        {
            using (var graphics = Graphics.FromImage(finalBitmap))
            {
                // Fill background with white to ensure a clean image.
                graphics.Clear(Aspose.Drawing.Color.White);

                // Draw each barcode at the desired coordinates.
                graphics.DrawImage(qrBitmap, 10, 10);          // QR Code at (10,10)
                graphics.DrawImage(pdf417Bitmap, 300, 10);    // PDF417 at (300,10)
                graphics.DrawImage(eanBitmap, 10, 300);      // EAN-13 at (10,300)
            }

            // -------------------- Save combined image --------------------
            using (var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                finalBitmap.Save(fileStream, ImageFormat.Png);
            }
        }

        // Release resources held by individual barcode bitmaps.
        qrBitmap.Dispose();
        pdf417Bitmap.Dispose();
        eanBitmap.Dispose();

        Console.WriteLine($"Combined barcode image saved to: {outputPath}");
    }
}