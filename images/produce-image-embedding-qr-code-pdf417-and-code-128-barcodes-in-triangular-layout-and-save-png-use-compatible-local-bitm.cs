// Title: Generate triangular layout of QR, PDF417, and Code 128 barcodes and save as PNG
// Description: This example creates QR, PDF417, and Code 128 barcodes, arranges them in a triangular pattern on a bitmap canvas, and saves the composite image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation combined with Aspose.Drawing bitmap composition. It shows how to use BarcodeGenerator for various symbologies, configure XDimension, render images, and draw them onto a single canvas using Graphics. Typical use cases include creating multi‑barcode labels, composite images for marketing, or batch processing where several barcodes must be presented together.
// Prompt: Produce an image embedding QR Code, PDF417, and Code 128 barcodes in a triangular layout and save PNG. Use a compatible local bitmap-composition backend.
// Tags: qr code, pdf417, code128, barcode generation, image composition, png output, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating multiple barcodes and composing them into a single image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates QR, PDF417, and Code 128 barcodes, arranges them triangularly, and saves the result as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "TriangularBarcodes.png");

        // Generate QR Code barcode
        using (var qrGenerator = new BarcodeGenerator(EncodeTypes.QR, "QR Sample"))
        {
            qrGenerator.Parameters.Barcode.XDimension.Pixels = 4f;
            using (Bitmap qrBitmap = qrGenerator.GenerateBarCodeImage())
            {
                // Generate PDF417 barcode
                using (var pdfGenerator = new BarcodeGenerator(EncodeTypes.Pdf417, "PDF417 Sample"))
                {
                    pdfGenerator.Parameters.Barcode.XDimension.Pixels = 4f;
                    using (Bitmap pdfBitmap = pdfGenerator.GenerateBarCodeImage())
                    {
                        // Generate Code 128 barcode
                        using (var code128Generator = new BarcodeGenerator(EncodeTypes.Code128, "CODE128"))
                        {
                            code128Generator.Parameters.Barcode.XDimension.Pixels = 4f;
                            using (Bitmap code128Bitmap = code128Generator.GenerateBarCodeImage())
                            {
                                // Calculate canvas dimensions and margins
                                int margin = 10;
                                int topRowHeight = Math.Max(qrBitmap.Height, pdfBitmap.Height);
                                int canvasWidth = qrBitmap.Width + pdfBitmap.Width + margin * 2;
                                int canvasHeight = topRowHeight + code128Bitmap.Height + margin * 3;

                                // Create a blank canvas to hold the composite image
                                using (Bitmap canvas = new Bitmap(canvasWidth, canvasHeight))
                                {
                                    using (Graphics graphics = Graphics.FromImage(canvas))
                                    {
                                        // Fill the background with white
                                        graphics.Clear(Aspose.Drawing.Color.White);

                                        // Determine positions for each barcode
                                        int qrX = margin;
                                        int qrY = margin;
                                        int pdfX = qrX + qrBitmap.Width + margin;
                                        int pdfY = margin;
                                        int code128X = (canvasWidth - code128Bitmap.Width) / 2;
                                        int code128Y = topRowHeight + margin * 2;

                                        // Draw the barcodes onto the canvas
                                        graphics.DrawImage(qrBitmap, qrX, qrY);
                                        graphics.DrawImage(pdfBitmap, pdfX, pdfY);
                                        graphics.DrawImage(code128Bitmap, code128X, code128Y);
                                    }

                                    // Save the final composite image as PNG
                                    using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                                    {
                                        canvas.Save(fs, ImageFormat.Png);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Triangular barcode image saved to: {outputPath}");
    }
}