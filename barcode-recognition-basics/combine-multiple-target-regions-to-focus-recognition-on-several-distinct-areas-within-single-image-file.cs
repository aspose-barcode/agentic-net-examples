// Title: Combine Multiple Target Regions for Barcode Recognition
// Description: Demonstrates generating QR and Code128 barcodes, merging them into one image, and recognizing each barcode by defining separate target regions.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and target region selection to limit recognition to specific areas. Developers often need to process composite images containing multiple barcodes and improve detection accuracy by focusing on defined rectangles.
// Prompt: Combine multiple target regions to focus recognition on several distinct areas within a single image file.
// Tags: qr, code128, barcode recognition, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates combining multiple target regions for barcode recognition using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates two barcodes, combines them into a single image,
    /// and reads each barcode by specifying separate target regions.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary directory for output files
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // -------------------- Generate QR barcode --------------------
        string qrText = "https://example.com";
        using (var qrGenerator = new BarcodeGenerator(EncodeTypes.QR, qrText))
        {
            using (var qrStream = new MemoryStream())
            {
                // Save QR barcode to memory as PNG
                qrGenerator.Save(qrStream, BarCodeImageFormat.Png);
                qrStream.Position = 0;

                // -------------------- Generate Code128 barcode --------------------
                string code128Text = "CODE128123";
                using (var code128Generator = new BarcodeGenerator(EncodeTypes.Code128, code128Text))
                {
                    using (var code128Stream = new MemoryStream())
                    {
                        // Save Code128 barcode to memory as PNG
                        code128Generator.Save(code128Stream, BarCodeImageFormat.Png);
                        code128Stream.Position = 0;

                        // -------------------- Load barcode images into bitmaps --------------------
                        using (var qrBitmap = new Bitmap(qrStream))
                        using (var code128Bitmap = new Bitmap(code128Stream))
                        {
                            // Determine combined image size with margins
                            int combinedWidth = Math.Max(qrBitmap.Width, code128Bitmap.Width) + 20;
                            int combinedHeight = qrBitmap.Height + code128Bitmap.Height + 30;

                            // Create a new bitmap to hold both barcodes
                            using (var combinedBitmap = new Bitmap(combinedWidth, combinedHeight))
                            {
                                using (var graphics = Graphics.FromImage(combinedBitmap))
                                {
                                    // Fill background with white
                                    graphics.Clear(Aspose.Drawing.Color.White);

                                    // Draw QR barcode at top-left with margin
                                    graphics.DrawImage(qrBitmap, 10, 10, qrBitmap.Width, qrBitmap.Height);

                                    // Draw Code128 barcode below QR with margin
                                    int code128Y = 10 + qrBitmap.Height + 10;
                                    graphics.DrawImage(code128Bitmap, 10, code128Y, code128Bitmap.Width, code128Bitmap.Height);
                                }

                                // Define target regions that exactly cover each barcode
                                var rectQr = new Rectangle(10, 10, qrBitmap.Width, qrBitmap.Height);
                                var rectCode128 = new Rectangle(10, 10 + qrBitmap.Height + 10, code128Bitmap.Width, code128Bitmap.Height);

                                // -------------------- Perform recognition using multiple target regions --------------------
                                using (var reader = new BarCodeReader())
                                {
                                    // Set the combined image and the array of target rectangles
                                    reader.SetBarCodeImage(combinedBitmap, new Rectangle[] { rectQr, rectCode128 });

                                    // Restrict decoding to QR and Code128 types for efficiency
                                    reader.SetBarCodeReadType(DecodeType.QR, DecodeType.Code128);

                                    Console.WriteLine("Reading barcodes from specified regions:");
                                    foreach (BarCodeResult result in reader.ReadBarCodes())
                                    {
                                        Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                                    }
                                }

                                // -------------------- Save combined image for reference (optional) --------------------
                                string combinedPath = Path.Combine(tempDir, "combined.png");
                                using (var outStream = new FileStream(combinedPath, FileMode.Create, FileAccess.Write))
                                {
                                    combinedBitmap.Save(outStream, ImageFormat.Png);
                                }
                            }
                        }
                    }
                }
            }
        }

        // Cleanup temporary directory (optional)
        // Directory.Delete(tempDir, true);
    }
}