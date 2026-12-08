// Title: Read QR Code from Image Region and Save Results to Text File
// Description: Demonstrates loading a bitmap, defining a region of interest, using BarCodeReader with a specific DecodeType to extract barcode text and its orientation, then writing the information to a report file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to work with the BarCodeReader class together with region-based scanning and decode type filtering. Typical use cases include processing scanned documents, extracting QR or other symbologies from specific areas, and logging results for further analysis. Developers often need to load images, specify a Rectangle, select a BaseDecodeType, iterate over BarCodeResult objects, and persist the extracted data.
// Prompt: Load bitmap, define Rectangle, use BarCodeReader with DecodeType, save barcode text and region angle to report.txt.
// Tags: barcode,qr,recognition,region,decode type,aspose.barcode,aspose.drawing,csharp,report

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that reads barcodes from a defined image region and writes results to a text report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads an image, scans a rectangular region for a specific barcode type, and records each barcode's text and angle.
    /// </summary>
    static void Main()
    {
        // Paths for the source image and the output report
        string imagePath = "sample.png";
        string reportPath = "report.txt";

        // Verify that the image file exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Define a region of interest within the image (example values)
        Rectangle region = new Rectangle(0, 0, 300, 300);

        // Choose the barcode symbology to decode (example: QR code)
        BaseDecodeType decodeType = DecodeType.QR;

        // Ensure any previous report file is removed so the output is fresh
        if (File.Exists(reportPath))
        {
            File.Delete(reportPath);
        }

        // Load the bitmap and create a BarCodeReader configured with the region and decode type
        using (Bitmap bitmap = new Bitmap(imagePath))
        using (BarCodeReader reader = new BarCodeReader(bitmap, region, decodeType))
        {
            // Iterate through all detected barcodes in the specified region
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Build a line containing the barcode text and its detected angle
                string line = $"CodeText:{result.CodeText}, Angle:{result.Region.Angle}";

                // Append the line to the report file
                File.AppendAllText(reportPath, line + Environment.NewLine);

                // Also write the line to the console for immediate feedback
                Console.WriteLine(line);
            }
        }

        // Inform the user that the report has been written
        Console.WriteLine($"Report written to {reportPath}");
    }
}