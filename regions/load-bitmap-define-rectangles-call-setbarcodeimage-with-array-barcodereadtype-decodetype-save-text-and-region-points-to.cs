// Title: Load bitmap, define regions, decode Code128 barcode and generate report
// Description: Demonstrates loading a barcode image, specifying multiple regions, decoding using BarCodeReader, and writing the decoded text and region details to a report file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, showcasing how to use BarcodeGenerator to create barcodes and BarCodeReader with SetBarCodeImage to process specific image regions. Typical use cases include batch scanning, region‑based decoding, and extracting barcode metadata for reporting. Developers often work with EncodeTypes, DecodeType, BarCodeImageFormat, and region geometry classes to implement custom scanning workflows.
// Prompt: Load bitmap, define Rectangles, call SetBarCodeImage with array, BarCodeReadType DecodeType, save text and region points to report.txt.
// Tags: code128, barcode reading, png, barcodereader, barcodelocation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code128 barcode, reads it from defined image regions,
/// and writes the decoded information along with region geometry to a text report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a temporary working directory for the generated image and report
        string workDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define file paths for the barcode image and the output report
        string barcodePath = Path.Combine(workDir, "sample.png");
        string reportPath = Path.Combine(workDir, "report.txt");

        // Generate a sample Code128 barcode image and save it as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Load the generated bitmap for recognition
        using (Bitmap bitmap = new Bitmap(barcodePath))
        {
            // Define two regions: the full image and a centered smaller area
            Rectangle fullRegion = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
            Rectangle smallRegion = new Rectangle(bitmap.Width / 4, bitmap.Height / 4, bitmap.Width / 2, bitmap.Height / 2);
            Rectangle[] regions = new Rectangle[] { fullRegion, smallRegion };

            // Initialize the barcode reader and configure it with the image and regions
            using (BarCodeReader reader = new BarCodeReader())
            {
                reader.SetBarCodeImage(bitmap, regions);
                // Restrict decoding to Code128 symbology
                reader.SetBarCodeReadType(DecodeType.Code128);

                // Perform barcode detection within the specified regions
                BarCodeResult[] results = reader.ReadBarCodes();

                // Write the detection results to the report file
                using (StreamWriter writer = new StreamWriter(reportPath, false))
                {
                    foreach (BarCodeResult result in results)
                    {
                        writer.WriteLine($"Code Type: {result.CodeTypeName}");
                        writer.WriteLine($"Code Text: {result.CodeText}");

                        // Output the bounding rectangle of the detected region
                        var rect = result.Region.Rectangle;
                        writer.WriteLine($"Region Rectangle: X={rect.X}, Y={rect.Y}, Width={rect.Width}, Height={rect.Height}");

                        // Output the polygon points that define the region shape
                        var points = result.Region.Points;
                        writer.WriteLine("Region Points:");
                        for (int i = 0; i < points.Length; i++)
                        {
                            writer.WriteLine($"  Point {i + 1}: X={points[i].X}, Y={points[i].Y}");
                        }

                        writer.WriteLine(new string('-', 40));
                    }
                }
            }
        }

        // Inform the user where the report has been saved
        Console.WriteLine($"Report written to: {reportPath}");
    }
}