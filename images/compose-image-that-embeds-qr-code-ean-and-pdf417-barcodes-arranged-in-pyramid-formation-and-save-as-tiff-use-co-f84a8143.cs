// Title: Composite Barcode Pyramid Image
// Description: Demonstrates generating QR Code, EAN13, and PDF417 barcodes, arranging them in a pyramid layout, and saving the result as a TIFF image.
// Category-Description: This example belongs to the Aspose.BarCode image composition category, showcasing how to use BarcodeGenerator (EncodeTypes) to create individual barcode images, combine them with Aspose.Drawing.Bitmap and Graphics, and export the composite to common image formats. Developers often need to merge multiple barcodes into a single printable asset for packaging, labeling, or marketing materials.
// Prompt: Compose an image that embeds QR Code, EAN, and PDF417 barcodes arranged in a pyramid formation and save as TIFF. Use a compatible local bitmap-composition backend.
// Tags: qr code, ean13, pdf417, barcode generation, image composition, tiff, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates creating a composite barcode image in a pyramid formation and saving it as a TIFF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates individual barcodes, composes them, and writes the output file.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the composite TIFF image.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CompositeBarcode.tiff");

        // -------------------- Generate QR Code --------------------
        Bitmap qrBitmap;
        using (var qrGenerator = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        {
            qrGenerator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            qrGenerator.Parameters.BackColor = Aspose.Drawing.Color.White;
            using (var bmp = qrGenerator.GenerateBarCodeImage())
            {
                qrBitmap = new Bitmap(bmp);
            }
        }

        // -------------------- Generate EAN13 --------------------
        Bitmap eanBitmap;
        using (var eanGenerator = new BarcodeGenerator(EncodeTypes.EAN13, "1234567890128"))
        {
            eanGenerator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            eanGenerator.Parameters.BackColor = Aspose.Drawing.Color.White;
            using (var bmp = eanGenerator.GenerateBarCodeImage())
            {
                eanBitmap = new Bitmap(bmp);
            }
        }

        // -------------------- Generate PDF417 --------------------
        Bitmap pdf417Bitmap;
        using (var pdf417Generator = new BarcodeGenerator(EncodeTypes.Pdf417, "PDF417 Sample Text"))
        {
            pdf417Generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            pdf417Generator.Parameters.BackColor = Aspose.Drawing.Color.White;
            using (var bmp = pdf417Generator.GenerateBarCodeImage())
            {
                pdf417Bitmap = new Bitmap(bmp);
            }
        }

        // -------------------- Calculate canvas size for pyramid layout --------------------
        int topWidth = qrBitmap.Width;
        int topHeight = qrBitmap.Height;

        int bottomWidth = eanBitmap.Width + pdf417Bitmap.Width;
        int bottomHeight = Math.Max(eanBitmap.Height, pdf417Bitmap.Height);

        int canvasWidth = Math.Max(topWidth, bottomWidth);
        int canvasHeight = topHeight + bottomHeight;

        // -------------------- Create composite bitmap and draw individual barcodes --------------------
        using (var composite = new Bitmap(canvasWidth, canvasHeight))
        {
            using (var graphics = Graphics.FromImage(composite))
            {
                // Fill the background with white.
                graphics.Clear(Aspose.Drawing.Color.White);

                // Draw QR Code centered at the top.
                int qrX = (canvasWidth - qrBitmap.Width) / 2;
                int qrY = 0;
                graphics.DrawImage(qrBitmap, qrX, qrY, qrBitmap.Width, qrBitmap.Height);

                // Draw EAN13 at the bottom left.
                int eanX = 0;
                int eanY = topHeight;
                graphics.DrawImage(eanBitmap, eanX, eanY, eanBitmap.Width, eanBitmap.Height);

                // Draw PDF417 at the bottom right.
                int pdfX = canvasWidth - pdf417Bitmap.Width;
                int pdfY = topHeight;
                graphics.DrawImage(pdf417Bitmap, pdfX, pdfY, pdf417Bitmap.Width, pdf417Bitmap.Height);
            }

            // Save the composite image as a TIFF file.
            composite.Save(outputPath, ImageFormat.Tiff);
        }

        // -------------------- Clean up individual bitmaps --------------------
        qrBitmap.Dispose();
        eanBitmap.Dispose();
        pdf417Bitmap.Dispose();

        Console.WriteLine($"Composite barcode image saved to: {outputPath}");
    }
}