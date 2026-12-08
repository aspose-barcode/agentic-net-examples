// Title: Generate combined QR, Code128, and ISBN barcodes and export as BMP
// Description: This example creates three different barcodes (QR Code, Code 128, and ISBN), stacks them vertically, and saves the resulting composition as a BMP image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation and Aspose.Drawing bitmap composition. It uses BarcodeGenerator to produce barcode images, then combines them on a Bitmap canvas with Graphics. Typical scenarios include creating multi‑symbology labels, composite images for printing, or preparing assets for UI display. Developers working with barcode creation, image manipulation, or batch export will find this pattern useful.
// Prompt: Generate an image with QR Code, Code 128, and ISBN barcodes placed in three vertical columns and export as BMP. Use a compatible local bitmap-composition backend.
// Tags: barcode, qr, code128, isbn, generation, bmp, aspose.barcode, aspose.drawing, image composition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating multiple barcode types, combining them into a single bitmap, and saving as BMP.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates QR, Code128, and ISBN barcodes, stacks them vertically, and writes the composite image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CombinedBarcodes.bmp");

        // Initialize barcode generators for QR, Code 128, and ISBN symbologies.
        using (var qrGenerator = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        using (var code128Generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        using (var isbnGenerator = new BarcodeGenerator(EncodeTypes.ISBN, "9780306406157"))
        {
            // Generate barcode images for each generator.
            using (var qrImage = qrGenerator.GenerateBarCodeImage())
            using (var code128Image = code128Generator.GenerateBarCodeImage())
            using (var isbnImage = isbnGenerator.GenerateBarCodeImage())
            {
                // Determine canvas dimensions: width is the widest barcode, height is the sum of all heights.
                int canvasWidth = Math.Max(qrImage.Width, Math.Max(code128Image.Width, isbnImage.Width));
                int canvasHeight = qrImage.Height + code128Image.Height + isbnImage.Height;

                // Create a bitmap canvas to hold the combined image.
                using (var canvas = new Bitmap(canvasWidth, canvasHeight))
                {
                    // Obtain a graphics object for drawing onto the canvas.
                    using (var graphics = Graphics.FromImage(canvas))
                    {
                        // Fill the background with white.
                        graphics.Clear(Color.White);

                        // Draw each barcode image sequentially, updating the vertical offset.
                        int offsetY = 0;
                        graphics.DrawImage(qrImage, new Point(0, offsetY));
                        offsetY += qrImage.Height;

                        graphics.DrawImage(code128Image, new Point(0, offsetY));
                        offsetY += code128Image.Height;

                        graphics.DrawImage(isbnImage, new Point(0, offsetY));
                    }

                    // Save the combined bitmap as a BMP file.
                    canvas.Save(outputPath, ImageFormat.Bmp);
                }
            }
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Combined barcode image saved to: {outputPath}");
    }
}