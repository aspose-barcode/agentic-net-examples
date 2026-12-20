// Title: Combine multiple barcodes into a single BMP image
// Description: Demonstrates generating QR Code, Code 128, and PDF417 barcodes, positioning them on a canvas, and saving the composite as a BMP file.
// Category-Description: This example belongs to the Aspose.BarCode image composition category, illustrating how to use BarcodeGenerator, Bitmap, and Graphics classes to create and merge different barcode symbologies. Typical use cases include generating composite labels, receipts, or packaging artwork where multiple barcodes must appear together. Developers often need to control placement offsets and output formats when building such combined images.
// Prompt: Assemble an image with QR Code, Code 128, and PDF417 symbols at given X Y offsets and save BMP. Use a compatible local bitmap-composition backend.
// Tags: barcode, qr code, code128, pdf417, image composition, bmp, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates three different barcode types, places them on a single canvas at specified offsets,
/// and saves the resulting image as a BMP file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates QR, Code128, and PDF417 barcodes,
    /// composes them onto a bitmap, and writes the output to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the combined image.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CombinedBarcodes.bmp");

        // Offsets (in pixels) for each barcode on the canvas.
        int qrX = 10, qrY = 10;
        int code128X = 200, code128Y = 10;
        int pdf417X = 10, pdf417Y = 200;

        // -------------------- Generate QR Code --------------------
        using (var qrGenerator = new BarcodeGenerator(EncodeTypes.QR, "QR Sample"))
        {
            using (Bitmap qrBitmap = qrGenerator.GenerateBarCodeImage())
            {
                // -------------------- Generate Code128 --------------------
                using (var code128Generator = new BarcodeGenerator(EncodeTypes.Code128, "CODE128"))
                {
                    using (Bitmap code128Bitmap = code128Generator.GenerateBarCodeImage())
                    {
                        // -------------------- Generate PDF417 --------------------
                        using (var pdf417Generator = new BarcodeGenerator(EncodeTypes.Pdf417, "PDF417 Sample"))
                        {
                            using (Bitmap pdf417Bitmap = pdf417Generator.GenerateBarCodeImage())
                            {
                                // Determine the required canvas size based on barcode dimensions and offsets.
                                int canvasWidth = Math.Max(qrBitmap.Width + qrX,
                                    Math.Max(code128Bitmap.Width + code128X, pdf417Bitmap.Width + pdf417X));
                                int canvasHeight = Math.Max(qrBitmap.Height + qrY,
                                    Math.Max(code128Bitmap.Height + code128Y, pdf417Bitmap.Height + pdf417Y));

                                // Create a blank canvas bitmap with the calculated dimensions.
                                using (Bitmap canvas = new Bitmap(canvasWidth, canvasHeight))
                                {
                                    using (Graphics graphics = Graphics.FromImage(canvas))
                                    {
                                        // Fill the background with white for better visibility.
                                        graphics.Clear(Aspose.Drawing.Color.White);

                                        // Draw each barcode onto the canvas at its designated offset.
                                        graphics.DrawImage(qrBitmap, qrX, qrY);
                                        graphics.DrawImage(code128Bitmap, code128X, code128Y);
                                        graphics.DrawImage(pdf417Bitmap, pdf417X, pdf417Y);
                                    }

                                    // Save the composed image as a BMP file.
                                    canvas.Save(outputPath, ImageFormat.Bmp);
                                }
                            }
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Combined barcode image saved to: {outputPath}");
    }
}