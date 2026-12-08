// Title: Read Code128 Barcodes from Central Region of JPEG and Export to CSV
// Description: Demonstrates how to load a JPEG image, restrict barcode detection to a central rectangular region, decode only Code128 symbology, and write the results to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It shows the use of BarCodeReader with a Bitmap source, region‑of‑interest filtering, and DecodeType selection. Typical scenarios include scanning specific areas of scanned documents or images where barcodes are expected, and exporting the findings for further processing. Developers often need to combine BarCodeReader, Rectangle, and output formats such as CSV.
// Prompt: Create BarCodeReader with JPEG file, define Rectangle covering central area, set DecodeType to Code128, export CSV.
// Tags: barcode, code128, csv, reader, region, aspose.barcode, image-processing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that reads Code128 barcodes from a specific region of a JPEG image
/// and exports the detection results to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output CSV.
        string imagePath = "sample.jpg";
        string csvPath = "result.csv";

        // Verify that the image file exists before proceeding.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the JPEG image into a Bitmap object.
        using (Bitmap bmp = new Bitmap(imagePath))
        {
            // Define a rectangle that covers the central half of the image.
            int rectX = bmp.Width / 4;
            int rectY = bmp.Height / 4;
            int rectWidth = bmp.Width / 2;
            int rectHeight = bmp.Height / 2;
            Rectangle region = new Rectangle(rectX, rectY, rectWidth, rectHeight);

            // Create a BarCodeReader that scans only the defined region for Code128 barcodes.
            using (BarCodeReader reader = new BarCodeReader(bmp, region, DecodeType.Code128))
            {
                // Perform the barcode detection.
                BarCodeResult[] results = reader.ReadBarCodes();

                // Write detection results to a CSV file.
                using (StreamWriter writer = new StreamWriter(csvPath, false))
                {
                    writer.WriteLine("CodeType,CodeText");
                    foreach (BarCodeResult result in results)
                    {
                        string line = $"{EscapeCsv(result.CodeTypeName)},{EscapeCsv(result.CodeText)}";
                        writer.WriteLine(line);
                    }
                }

                Console.WriteLine($"CSV exported to {csvPath}");
            }
        }
    }

    /// <summary>
    /// Escapes a string for safe inclusion in a CSV file.
    /// </summary>
    /// <param name="value">The string to escape.</param>
    /// <returns>The escaped CSV string.</returns>
    static string EscapeCsv(string value)
    {
        // Enclose the value in quotes if it contains commas, quotes, or newlines.
        if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
        {
            value = value.Replace("\"", "\"\"");
            return $"\"{value}\"";
        }
        return value;
    }
}