// Title: Read QR Code from Image and Export Results to Text File
// Description: Demonstrates loading a bitmap, defining a region, decoding QR barcodes with Aspose.BarCode, and writing the decoded text and region coordinates to a report file.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, illustrating how to use BarCodeReader, DecodeType, and related classes to extract barcode data from images. Typical scenarios include scanning documents, processing scanned forms, or reading QR codes from photos. Developers often need to define specific regions, handle multiple symbologies, and output results for further processing or reporting.
// Prompt: Load bitmap, define Rectangle, call SetBarCodeImage, set BarCodeReadType to DecodeType, save text and region points to report.txt.
// Tags: barcode recognition, qr code, decode, image processing, aspose.barcode, c#, report generation

using System;
using System.IO;
using Aspose.Drawing;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode recognition using Aspose.BarCode: loads an image, reads QR codes, and writes results to a text report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the image, configures the reader, extracts barcode data, and writes a report.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output report
        string imagePath = "sample.png";
        string reportPath = "report.txt";

        // Verify that the image file exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the bitmap from the specified file
        using (Bitmap bitmap = new Bitmap(imagePath))
        {
            // Define a rectangle covering the entire image (can be adjusted to a specific region)
            Rectangle region = new Rectangle(0, 0, bitmap.Width, bitmap.Height);

            // Initialize the barcode reader for QR codes (other DecodeType values can be used as needed)
            using (BarCodeReader reader = new BarCodeReader(bitmap, DecodeType.QR))
            {
                // Associate the bitmap and region with the reader
                reader.SetBarCodeImage(bitmap, region);

                // Perform barcode detection and decoding
                BarCodeResult[] results = reader.ReadBarCodes();

                // Write decoded text and region points to the report file
                using (StreamWriter writer = new StreamWriter(reportPath, false))
                {
                    foreach (BarCodeResult result in results)
                    {
                        writer.WriteLine($"CodeText: {result.CodeText}");
                        writer.WriteLine("Region Points:");
                        foreach (Point pt in result.Region.Points)
                        {
                            writer.WriteLine($"  ({pt.X}, {pt.Y})");
                        }
                        writer.WriteLine();
                    }
                }

                Console.WriteLine($"Report written to {reportPath}");
            }
        }
    }
}