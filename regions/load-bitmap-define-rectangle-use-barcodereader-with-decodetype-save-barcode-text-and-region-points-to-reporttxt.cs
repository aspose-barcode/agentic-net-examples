// Title: Read QR Code from Bitmap and Export Results to Text File
// Description: This example creates a QR code image, loads it as a bitmap, defines a rectangle covering the whole image, and uses BarCodeReader to decode the QR code. The decoded text and region points are written to a report file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition workflow using BarCodeReader with a specified DecodeType. Shows how to generate a barcode, load it as a bitmap, define a region, decode specific symbology, and export the result and barcode location points. Useful for developers needing to process images, extract barcode data, and log detection details using Aspose.BarCode classes such as BarcodeGenerator, BarCodeReader, DecodeType, and BarCodeResult.
// Prompt: Load bitmap, define Rectangle, use BarCodeReader with DecodeType, save barcode text and region points to report.txt.
// Tags: barcode,qr,recognition,decode,region,aspose.barcode,aspose.drawing,csharp,report

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a QR code, reading it from a bitmap, and writing the decoded information to a text report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR code image, reads it, and creates a report file with the decoded text and region points.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Step 1: Generate a sample QR code image and save it to a temporary file.
        // --------------------------------------------------------------------
        string imagePath = Path.Combine(Path.GetTempPath(), "sample_barcode.png");
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello World"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image was created successfully.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create sample barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // Step 2: Load the bitmap and define a rectangle that covers the entire image.
        // --------------------------------------------------------------------
        using (Bitmap bmp = new Bitmap(imagePath))
        {
            var rect = new Rectangle(0, 0, bmp.Width, bmp.Height);

            // --------------------------------------------------------------------
            // Step 3: Specify the decode type (QR) and create a BarCodeReader for the region.
            // --------------------------------------------------------------------
            BaseDecodeType decodeType = DecodeType.QR;

            // --------------------------------------------------------------------
            // Step 4: Read barcodes within the defined rectangle.
            // --------------------------------------------------------------------
            using (var reader = new BarCodeReader(bmp, rect, decodeType))
            {
                BarCodeResult[] results = reader.ReadBarCodes();

                // --------------------------------------------------------------------
                // Step 5: Write each decoded result and its region points to a report file.
                // --------------------------------------------------------------------
                string reportPath = Path.Combine(Directory.GetCurrentDirectory(), "report.txt");
                using (var writer = new StreamWriter(reportPath, false))
                {
                    foreach (BarCodeResult result in results)
                    {
                        writer.WriteLine($"CodeText: {result.CodeText}");
                        writer.Write("Points: ");
                        var points = result.Region.Points;
                        for (int i = 0; i < points.Length; i++)
                        {
                            writer.Write($"({points[i].X},{points[i].Y})");
                            if (i < points.Length - 1) writer.Write("; ");
                        }
                        writer.WriteLine();
                    }
                }

                Console.WriteLine($"Report written to {reportPath}");
            }
        }
    }
}