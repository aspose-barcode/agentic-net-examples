// Title: Load bitmap, define overlapping regions, read barcodes and generate geometry report
// Description: Demonstrates loading a barcode image, specifying overlapping rectangular regions for scanning, and exporting the detected barcode geometry to a text report.
// Category-Description: This example belongs to the Aspose.BarCode region‑based scanning category. It showcases the BarCodeReader.SetBarCodeImage method with custom Rectangle arrays, enabling focused decoding of specific image areas. Typical use cases include processing large images, scanning predefined zones, or handling overlapping regions where multiple barcodes may appear. Developers often use BarcodeGenerator, BarCodeReader, and related geometry classes to generate, read, and analyze barcode locations.
// Prompt: Load bitmap, define overlapping Rectangles, use SetBarCodeImage, export combined region geometry to geometry_report.txt.
// Tags: barcode, code128, region, geometry, report, aspose.barcode, barcodegeneration, barcoderecognition, imageprocessing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates loading a barcode image, defining overlapping scan regions,
/// reading barcodes within those regions, and writing a geometry report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it using overlapping
    /// rectangles, and writes detection details to a text file.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare temporary working directory and file paths
        // --------------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "sample_barcode.png");
        string reportPath = Path.Combine(tempDir, "geometry_report.txt");

        // --------------------------------------------------------------------
        // Generate a sample Code128 barcode image and save it to disk
        // --------------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // Load the generated bitmap for region‑based reading
        // --------------------------------------------------------------------
        using (Bitmap bitmap = new Bitmap(barcodePath))
        {
            // Define two overlapping rectangles that will serve as target regions
            Rectangle rect1 = new Rectangle(0, 0, 200, 200);
            Rectangle rect2 = new Rectangle(100, 100, 200, 200); // overlaps with rect1

            // ----------------------------------------------------------------
            // Create a BarCodeReader, assign the bitmap with the defined regions,
            // and configure it to decode only Code128 barcodes
            // ----------------------------------------------------------------
            using (BarCodeReader reader = new BarCodeReader())
            {
                reader.SetBarCodeImage(bitmap, new Rectangle[] { rect1, rect2 });
                reader.SetBarCodeReadType(DecodeType.Code128);

                // Perform the barcode detection within the specified regions
                BarCodeResult[] results = reader.ReadBarCodes();

                // ----------------------------------------------------------------
                // Write a detailed geometry report to a text file
                // ----------------------------------------------------------------
                using (StreamWriter writer = new StreamWriter(reportPath, false))
                {
                    writer.WriteLine("Geometry Report");
                    writer.WriteLine($"Source Image: {barcodePath}");
                    writer.WriteLine("Defined Regions (overlapping):");
                    writer.WriteLine($"  Region 1: X={rect1.X}, Y={rect1.Y}, Width={rect1.Width}, Height={rect1.Height}");
                    writer.WriteLine($"  Region 2: X={rect2.X}, Y={rect2.Y}, Width={rect2.Width}, Height={rect2.Height}");
                    writer.WriteLine();
                    writer.WriteLine("Detected Barcodes:");

                    if (results.Length == 0)
                    {
                        writer.WriteLine("  No barcodes detected.");
                    }
                    else
                    {
                        for (int i = 0; i < results.Length; i++)
                        {
                            var result = results[i];
                            var bounds = result.Region.Rectangle;
                            writer.WriteLine($"  Barcode {i + 1}:");
                            writer.WriteLine($"    Type: {result.CodeTypeName}");
                            writer.WriteLine($"    Text: {result.CodeText}");
                            writer.WriteLine($"    Region: X={bounds.X}, Y={bounds.Y}, Width={bounds.Width}, Height={bounds.Height}");
                            writer.WriteLine($"    Angle: {result.Region.Angle}");
                        }
                    }
                }
            }
        }

        // Inform the user where the report was saved
        Console.WriteLine($"Report written to: {reportPath}");
    }
}