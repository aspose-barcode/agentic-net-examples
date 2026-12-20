// Title: Combine QR Code, PDF417, and ISBN Barcodes into a Single JPEG Image
// Description: Generates three different barcodes (QR Code, PDF417, ISBN), positions them on a canvas, and saves the result as a JPEG file.
// Category-Description: This example demonstrates Aspose.BarCode barcode generation and image composition using Aspose.Drawing. It showcases the BarcodeGenerator class for creating QR, PDF417, and ISBN symbologies, and combines the resulting Bitmap images with Graphics to produce a single output image. Typical use cases include creating composite barcode layouts for marketing materials, product packaging, or documentation where multiple barcode types are required together.
// Prompt: Create an image with QR Code, PDF417, and ISBN barcodes at top‑left, center, and bottom‑right and save JPEG. Use a compatible local bitmap-composition backend.
// Tags: qr code, pdf417, isbn, barcode generation, image composition, jpeg, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates how to generate multiple barcodes, arrange them on a canvas, and save the combined image as JPEG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates QR, PDF417, and ISBN barcodes, draws them onto a single bitmap, and writes the result to a JPEG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CombinedBarcodes.jpg");

        // Create QR Code barcode generator.
        using (var qrGenerator = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        {
            // Render QR Code to a bitmap.
            using (Bitmap qrBitmap = qrGenerator.GenerateBarCodeImage())
            {
                // Create PDF417 barcode generator.
                using (var pdf417Generator = new BarcodeGenerator(EncodeTypes.Pdf417, "PDF417 Sample"))
                {
                    // Render PDF417 to a bitmap.
                    using (Bitmap pdf417Bitmap = pdf417Generator.GenerateBarCodeImage())
                    {
                        // Create ISBN barcode generator.
                        using (var isbnGenerator = new BarcodeGenerator(EncodeTypes.ISBN, "9780306406157"))
                        {
                            // Render ISBN to a bitmap.
                            using (Bitmap isbnBitmap = isbnGenerator.GenerateBarCodeImage())
                            {
                                // Determine canvas size: the widest barcode plus margin, and total height of all barcodes plus margins.
                                int canvasWidth = Math.Max(qrBitmap.Width, Math.Max(pdf417Bitmap.Width, isbnBitmap.Width)) + 100;
                                int canvasHeight = qrBitmap.Height + pdf417Bitmap.Height + isbnBitmap.Height + 200;

                                // Create a blank canvas bitmap with the calculated dimensions.
                                using (Bitmap canvas = new Bitmap(canvasWidth, canvasHeight))
                                {
                                    // Obtain a Graphics object for drawing onto the canvas.
                                    using (Graphics graphics = Graphics.FromImage(canvas))
                                    {
                                        // Fill the background with white.
                                        graphics.Clear(Color.White);

                                        // Draw the QR Code at the top‑left corner.
                                        int qrX = 20;
                                        int qrY = 20;
                                        graphics.DrawImage(qrBitmap, new Rectangle(qrX, qrY, qrBitmap.Width, qrBitmap.Height));

                                        // Draw the PDF417 barcode centered on the canvas.
                                        int pdfX = (canvasWidth - pdf417Bitmap.Width) / 2;
                                        int pdfY = (canvasHeight - pdf417Bitmap.Height) / 2;
                                        graphics.DrawImage(pdf417Bitmap, new Rectangle(pdfX, pdfY, pdf417Bitmap.Width, pdf417Bitmap.Height));

                                        // Draw the ISBN barcode at the bottom‑right corner.
                                        int isbnX = canvasWidth - isbnBitmap.Width - 20;
                                        int isbnY = canvasHeight - isbnBitmap.Height - 20;
                                        graphics.DrawImage(isbnBitmap, new Rectangle(isbnX, isbnY, isbnBitmap.Width, isbnBitmap.Height));
                                    }

                                    // Save the combined image as a JPEG file.
                                    canvas.Save(outputPath, ImageFormat.Jpeg);
                                }
                            }
                        }
                    }
                }
            }
        }

        // Inform the user where the image was saved.
        Console.WriteLine($"Combined barcode image saved to: {outputPath}");
    }
}