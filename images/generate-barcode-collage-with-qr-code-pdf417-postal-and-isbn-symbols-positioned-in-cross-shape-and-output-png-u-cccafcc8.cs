// Title: Barcode collage generation with QR, PDF417, Australia Post, and ISBN symbols
// Description: Demonstrates creating four different barcodes and arranging them in a cross‑shaped collage saved as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode image generation and composition category. It showcases the BarcodeGenerator class for various symbologies, the Aspose.Drawing Bitmap and Graphics classes for bitmap manipulation, and typical scenarios such as creating composite barcode images for marketing, packaging, or documentation. Developers often need to combine multiple barcodes into a single visual asset, and this pattern illustrates how to do so with Aspose.BarCode.
// Prompt: Generate a barcode collage with QR Code, PDF417, postal, and ISBN symbols positioned in a cross shape and output PNG. Use a compatible local bitmap-composition backend.
// Tags: barcode, qr, pdf417, australia post, isbn, collage, png, aspose.barcode, image composition, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a barcode collage using Aspose.BarCode and Aspose.Drawing.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates individual barcodes, composes them into a cross‑shaped canvas, and saves the result as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "collage.png");

        // Desired size for each individual barcode (in pixels)
        const float barcodeWidth = 200f;
        const float barcodeHeight = 200f;

        // -------------------- Generate QR Code barcode --------------------
        using (var qrGen = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        {
            qrGen.Parameters.AutoSizeMode = AutoSizeMode.Nearest;
            qrGen.Parameters.ImageWidth.Pixels = barcodeWidth;
            qrGen.Parameters.ImageHeight.Pixels = barcodeHeight;
            using (var qrBmp = qrGen.GenerateBarCodeImage())
            {
                // -------------------- Generate PDF417 barcode --------------------
                using (var pdf417Gen = new BarcodeGenerator(EncodeTypes.Pdf417, "PDF417 Sample Text"))
                {
                    pdf417Gen.Parameters.AutoSizeMode = AutoSizeMode.Nearest;
                    pdf417Gen.Parameters.ImageWidth.Pixels = barcodeWidth;
                    pdf417Gen.Parameters.ImageHeight.Pixels = barcodeHeight;
                    using (var pdf417Bmp = pdf417Gen.GenerateBarCodeImage())
                    {
                        // -------------------- Generate Australia Post barcode --------------------
                        using (var postalGen = new BarcodeGenerator(EncodeTypes.AustraliaPost, "1100000000"))
                        {
                            postalGen.Parameters.AutoSizeMode = AutoSizeMode.Nearest;
                            postalGen.Parameters.ImageWidth.Pixels = barcodeWidth;
                            postalGen.Parameters.ImageHeight.Pixels = barcodeHeight;
                            using (var postalBmp = postalGen.GenerateBarCodeImage())
                            {
                                // -------------------- Generate ISBN barcode --------------------
                                using (var isbnGen = new BarcodeGenerator(EncodeTypes.ISBN, "9780306406157"))
                                {
                                    isbnGen.Parameters.AutoSizeMode = AutoSizeMode.Nearest;
                                    isbnGen.Parameters.ImageWidth.Pixels = barcodeWidth;
                                    isbnGen.Parameters.ImageHeight.Pixels = barcodeHeight;
                                    using (var isbnBmp = isbnGen.GenerateBarCodeImage())
                                    {
                                        // -------------------- Create canvas bitmap (3x3 grid) --------------------
                                        int canvasWidth = (int)(barcodeWidth * 3);
                                        int canvasHeight = (int)(barcodeHeight * 3);
                                        using (var canvas = new Bitmap(canvasWidth, canvasHeight))
                                        {
                                            using (var graphics = Graphics.FromImage(canvas))
                                            {
                                                // Fill background with white
                                                graphics.Clear(Aspose.Drawing.Color.White);

                                                // Position barcodes to form a cross shape
                                                // Top (QR)
                                                graphics.DrawImage(qrBmp, barcodeWidth, 0);
                                                // Right (PDF417)
                                                graphics.DrawImage(pdf417Bmp, barcodeWidth * 2, barcodeHeight);
                                                // Bottom (Postal)
                                                graphics.DrawImage(postalBmp, barcodeWidth, barcodeHeight * 2);
                                                // Left (ISBN)
                                                graphics.DrawImage(isbnBmp, 0, barcodeHeight);
                                            }

                                            // Save the final collage as PNG
                                            canvas.Save(outputPath, ImageFormat.Png);
                                        }

                                        Console.WriteLine($"Barcode collage saved to: {outputPath}");
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}