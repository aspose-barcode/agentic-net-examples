// Title: Read Multiple Barcode Types from a Bitmap Region and Generate a Text Report
// Description: Demonstrates loading a bitmap, configuring BarCodeReader with a specific rectangle, decoding multiple barcode symbologies, and saving the decoded text and region coordinates to a report file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader, SetBarCodeImage, and SetBarCodeReadType for multi‑symbology decoding. Typical use cases include processing scanned images, extracting data from various barcode types, and logging results for further analysis. Developers often need to specify a region of interest and handle multiple decode types, which this snippet showcases.
// Prompt: Load bitmap, instantiate BarCodeReader, call SetBarCodeImage with Rectangle, set BarCodeReadType to MultiDecodeType, save text and region points to report.txt.
// Tags: barcode,recognition,multidecode,bitmap,region,report,aspose.barcode,code128,qr,pdf417

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a barcode image, reads multiple barcode types from a defined region,
/// and writes the decoded information along with region coordinates to a text report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Generate a sample barcode image (Code128) to work with.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Create a bitmap representation of the generated barcode.
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Define a rectangle that covers the entire bitmap area.
                Rectangle region = new Rectangle(0, 0, bitmap.Width, bitmap.Height);

                // Initialize the barcode reader.
                using (var reader = new BarCodeReader())
                {
                    // Assign the bitmap and the region of interest to the reader.
                    reader.SetBarCodeImage(bitmap, region);

                    // Configure the reader to decode multiple barcode symbologies (Code128, QR, PDF417).
                    reader.SetBarCodeReadType(DecodeType.Code128, DecodeType.QR, DecodeType.Pdf417);

                    // Perform the decoding operation.
                    BarCodeResult[] results = reader.ReadBarCodes();

                    // Build a textual report containing decoded data and region details.
                    StringBuilder report = new StringBuilder();
                    foreach (BarCodeResult result in results)
                    {
                        report.AppendLine($"CodeType: {result.CodeTypeName}");
                        report.AppendLine($"CodeText: {result.CodeText}");

                        // Extract and log the bounding rectangle of the detected barcode.
                        var rect = result.Region.Rectangle;
                        report.AppendLine($"Region Rectangle: X={rect.X}, Y={rect.Y}, Width={rect.Width}, Height={rect.Height}");

                        // Extract and log the corner points of the detected barcode region.
                        var points = result.Region.Points;
                        for (int i = 0; i < points.Length; i++)
                        {
                            report.AppendLine($"Point {i + 1}: X={points[i].X}, Y={points[i].Y}");
                        }

                        report.AppendLine(new string('-', 40));
                    }

                    // Write the assembled report to a file named "report.txt".
                    string reportPath = "report.txt";
                    File.WriteAllText(reportPath, report.ToString());

                    // Inform the user where the report has been saved.
                    Console.WriteLine($"Report written to {Path.GetFullPath(reportPath)}");
                }
            }
        }
    }
}