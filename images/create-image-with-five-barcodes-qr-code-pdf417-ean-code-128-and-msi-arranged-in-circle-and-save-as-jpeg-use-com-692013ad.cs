// Title: Generate a circular arrangement of multiple barcodes and save as JPEG
// Description: Creates five different barcodes (QR, PDF417, EAN13, Code128, MSI), places them evenly around a circle on a bitmap canvas, and saves the composition as a JPEG image.
// Category-Description: This example demonstrates Aspose.BarCode barcode generation combined with Aspose.Drawing bitmap composition. It shows how to use BarcodeGenerator to create various symbologies, arrange the resulting images on a Graphics canvas, and export the final composition. Typical scenarios include creating composite barcode graphics for marketing, packaging, or UI displays where multiple codes need to be shown together.
// Prompt: Create an image with five barcodes—QR Code, PDF417, EAN, Code 128, and MSI—arranged in a circle and save as JPEG. Use a compatible local bitmap-composition backend.
// Tags: qr, pdf417, ean13, code128, msi, barcode generation, image composition, jpeg, aspose.barcode, aspose.drawing

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating multiple barcode types, arranging them in a circular layout,
/// and saving the result as a JPEG image using Aspose.BarCode and Aspose.Drawing.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates barcodes, composes them on a canvas,
    /// and writes the final image to the output folder.
    /// </summary>
    static void Main()
    {
        // Prepare output directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }
        string outputPath = Path.Combine(outputDir, "BarcodesCircle.jpg");

        // Define barcode specifications (type and data)
        var specs = new List<(BaseEncodeType type, string text)>
        {
            (EncodeTypes.QR, "https://example.com"),
            (EncodeTypes.Pdf417, "PDF417 Sample Text"),
            (EncodeTypes.EAN13, "123456789012"),
            (EncodeTypes.Code128, "CODE128123"),
            (EncodeTypes.MSI, "123456")
        };

        // Generate individual barcode bitmaps
        var barcodeBitmaps = new List<Bitmap>();
        foreach (var spec in specs)
        {
            using (var generator = new BarcodeGenerator(spec.type, spec.text))
            {
                // Generate bitmap for the current barcode
                Bitmap bmp = generator.GenerateBarCodeImage();
                barcodeBitmaps.Add(bmp);
            }
        }

        // Canvas dimensions and circle parameters
        int canvasWidth = 800;
        int canvasHeight = 800;
        int centerX = canvasWidth / 2;
        int centerY = canvasHeight / 2;
        int radius = 300;

        // Create a blank canvas bitmap
        using (Bitmap canvas = new Bitmap(canvasWidth, canvasHeight))
        {
            using (Graphics g = Graphics.FromImage(canvas))
            {
                // Fill background with white
                g.Clear(Color.White);

                // Position each barcode bitmap around the circle
                for (int i = 0; i < barcodeBitmaps.Count; i++)
                {
                    double angle = 2 * Math.PI * i / barcodeBitmaps.Count;
                    int bmpWidth = barcodeBitmaps[i].Width;
                    int bmpHeight = barcodeBitmaps[i].Height;

                    int x = centerX + (int)(radius * Math.Cos(angle)) - bmpWidth / 2;
                    int y = centerY + (int)(radius * Math.Sin(angle)) - bmpHeight / 2;

                    g.DrawImage(barcodeBitmaps[i], x, y, bmpWidth, bmpHeight);
                }
            }

            // Save the composed image as JPEG
            canvas.Save(outputPath, ImageFormat.Jpeg);
        }

        // Release resources held by individual barcode bitmaps
        foreach (var bmp in barcodeBitmaps)
        {
            bmp.Dispose();
        }

        Console.WriteLine($"Barcodes image saved to: {outputPath}");
    }
}