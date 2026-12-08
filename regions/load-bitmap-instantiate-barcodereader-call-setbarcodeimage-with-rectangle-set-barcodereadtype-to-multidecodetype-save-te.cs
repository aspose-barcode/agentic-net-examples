// Title: Read multiple barcodes from an image region and export results to a text report
// Description: Demonstrates loading a bitmap, configuring BarCodeReader with a specific rectangle, performing multi‑decode, and writing each barcode's type, text, and region points to a report file.
// Category-Description: This example belongs to the Aspose.BarCode image‑recognition category. It shows how to use BarCodeReader together with Aspose.Drawing.Bitmap to scan a defined area of an image for any supported barcode symbology. Typical use cases include batch processing of scanned documents, extracting data from labels, or validating multiple barcodes in a single picture. Developers often need to set the reading region, enable multi‑decode, and persist the decoded information for further processing.
// Prompt: Load bitmap, instantiate BarCodeReader, call SetBarCodeImage with Rectangle, set BarCodeReadType to MultiDecodeType, save text and region points to report.txt.
// Tags: barcode, multidecode, region, text output, aspose.barcode, aspose.drawing, c#

using System;
using System.IO;
using Aspose.Drawing;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads all barcodes from a specified image region
/// and writes the decoded information and region points to a text report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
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

        // Remove any existing report to start with a clean file
        if (File.Exists(reportPath))
        {
            File.Delete(reportPath);
        }

        // Load the image into a bitmap object
        using (Bitmap bitmap = new Bitmap(imagePath))
        {
            // Define a rectangle that covers the entire bitmap
            Rectangle region = new Rectangle(0, 0, bitmap.Width, bitmap.Height);

            // Create a BarCodeReader instance for barcode detection
            using (BarCodeReader reader = new BarCodeReader())
            {
                // Assign the bitmap and the region to the reader
                reader.SetBarCodeImage(bitmap, region);

                // Perform multi‑decode to read all supported barcode types in the region
                BarCodeResult[] results = reader.ReadBarCodes();

                // Iterate through each detected barcode result
                foreach (BarCodeResult result in results)
                {
                    // Write the barcode type and decoded text to the report
                    string line = $"{result.CodeTypeName}:{result.CodeText}";
                    File.AppendAllText(reportPath, line + Environment.NewLine);

                    // Write the coordinates of the barcode region points
                    var points = result.Region.Points;
                    for (int i = 0; i < points.Length; i++)
                    {
                        string pointStr = $"Point{i}:({points[i].X},{points[i].Y})";
                        File.AppendAllText(reportPath, pointStr + Environment.NewLine);
                    }

                    // Add an empty line to separate entries
                    File.AppendAllText(reportPath, Environment.NewLine);
                }
            }
        }

        // Inform the user that the report has been generated
        Console.WriteLine($"Report written to {reportPath}");
    }
}