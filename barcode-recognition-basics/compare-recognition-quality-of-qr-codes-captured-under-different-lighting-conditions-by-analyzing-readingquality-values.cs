// Title: Compare QR code recognition quality under varying lighting conditions
// Description: Demonstrates generating a QR code, creating darkened and brightened variants, and evaluating their reading quality using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarcodeGenerator, BarCodeReader, and related classes to assess detection confidence and ReadingQuality across different image conditions. Developers often need to test barcode readability under diverse lighting for quality control, scanner calibration, or image preprocessing pipelines. The snippet shows typical workflow for generating barcodes, manipulating images, and extracting quality metrics.
// Prompt: Compare recognition quality of QR codes captured under different lighting conditions by analyzing ReadingQuality values.
// Tags: qr, barcode, recognition, readingquality, lighting, image-processing, aspose.barcode, generation, decoding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a QR code, creates dark and bright variants,
/// and compares their recognition quality using Aspose.BarCode's ReadingQuality metric.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates test images, reads them, and prints quality metrics.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a temporary folder to store generated images
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "QrQuality_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Text to encode in the QR code
        string codeText = "Sample QR Code";

        // Paths for the three test images: normal, darkened, and brightened
        string normalPath = Path.Combine(tempFolder, "qr_normal.png");
        string darkPath   = Path.Combine(tempFolder, "qr_dark.png");
        string brightPath = Path.Combine(tempFolder, "qr_bright.png");

        // --------------------------------------------------------------------
        // Generate a standard (normal lighting) QR code image
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            generator.Save(normalPath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Create a darkened version of the QR code to simulate low-light conditions
        // --------------------------------------------------------------------
        using (var original = new Bitmap(normalPath))
        {
            using (var darkBitmap = new Bitmap(original.Width, original.Height, original.PixelFormat))
            {
                using (var graphics = Graphics.FromImage(darkBitmap))
                {
                    // Copy original image onto the new bitmap
                    graphics.DrawImage(original, 0, 0, original.Width, original.Height);
                    // Overlay a semi-transparent black rectangle to darken the image
                    using (var brush = new SolidBrush(Color.FromArgb(100, Color.Black)))
                    {
                        graphics.FillRectangle(brush, 0, 0, darkBitmap.Width, darkBitmap.Height);
                    }
                }
                darkBitmap.Save(darkPath, Aspose.Drawing.Imaging.ImageFormat.Png);
            }
        }

        // --------------------------------------------------------------------
        // Create a brightened version of the QR code to simulate overexposed lighting
        // --------------------------------------------------------------------
        using (var original = new Bitmap(normalPath))
        {
            using (var brightBitmap = new Bitmap(original.Width, original.Height, original.PixelFormat))
            {
                using (var graphics = Graphics.FromImage(brightBitmap))
                {
                    // Copy original image onto the new bitmap
                    graphics.DrawImage(original, 0, 0, original.Width, original.Height);
                    // Overlay a semi-transparent white rectangle to brighten the image
                    using (var brush = new SolidBrush(Color.FromArgb(100, Color.White)))
                    {
                        graphics.FillRectangle(brush, 0, 0, brightBitmap.Width, brightBitmap.Height);
                    }
                }
                brightBitmap.Save(brightPath, Aspose.Drawing.Imaging.ImageFormat.Png);
            }
        }

        // --------------------------------------------------------------------
        // List of image files to be analyzed for barcode recognition quality
        // --------------------------------------------------------------------
        string[] imageFiles = new[] { normalPath, darkPath, brightPath };

        // Specify that we are decoding QR codes
        BaseDecodeType decodeType = DecodeType.QR;

        // --------------------------------------------------------------------
        // Iterate over each image, read the barcode, and output quality metrics
        // --------------------------------------------------------------------
        foreach (string imagePath in imageFiles)
        {
            if (!File.Exists(imagePath))
            {
                Console.WriteLine($"File not found: {imagePath}");
                continue;
            }

            using (var reader = new BarCodeReader(imagePath, decodeType))
            {
                try
                {
                    BarCodeResult[] results = reader.ReadBarCodes();

                    if (results.Length == 0)
                    {
                        Console.WriteLine($"No barcode detected in {Path.GetFileName(imagePath)}");
                    }
                    else
                    {
                        foreach (BarCodeResult result in results)
                        {
                            Console.WriteLine($"File: {Path.GetFileName(imagePath)}");
                            Console.WriteLine($"  CodeType: {result.CodeTypeName}");
                            Console.WriteLine($"  CodeText: {result.CodeText}");
                            Console.WriteLine($"  Confidence: {result.Confidence}");
                            Console.WriteLine($"  ReadingQuality: {result.ReadingQuality}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error reading {Path.GetFileName(imagePath)}: {ex.Message}");
                }
            }
        }

        // --------------------------------------------------------------------
        // Optional cleanup: delete the temporary folder and its contents
        // --------------------------------------------------------------------
        // Directory.Delete(tempFolder, true);
    }
}