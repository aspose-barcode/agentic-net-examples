// Title: Read multiple barcodes from overlapping regions in an image
// Description: Demonstrates loading a bitmap, defining overlapping rectangular regions, and using Aspose.BarCode's SetBarCodeImage with MultiDecode to extract barcode data from each region.
// Category-Description: This example belongs to the Aspose.BarCode image processing and recognition category, showcasing how to work with the BarCodeReader, BarcodeGenerator, and region-based decoding. Typical use cases include scanning documents or product images where multiple barcodes may appear in overlapping areas, requiring developers to define custom regions and retrieve both rectangle and quadrangle coordinates of detected codes.
// Prompt: Load bitmap, define overlapping Rectangles, call SetBarCodeImage with array, BarCodeReadType MultiDecodeType, save region rectangle and quadrangle to report.txt.
// Tags: barcode, multidecode, region, rectangle, quadrangle, aspose.barcode, image-processing, report

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates reading multiple barcodes from overlapping regions of an image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a sample barcode image if missing, defines overlapping regions,
    /// reads barcodes within those regions, and writes a report containing code type, text, and region geometry.
    /// </summary>
    static void Main()
    {
        // Path to the source image
        string imagePath = "sample.png";

        // Ensure the sample image exists; generate one if it does not
        if (!File.Exists(imagePath))
        {
            // Create a simple Code128 barcode and save it as PNG
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
            {
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // Load the bitmap from the file
        using (var bitmap = new Bitmap(imagePath))
        {
            // Define two overlapping rectangular regions to scan
            var rect1 = new Rectangle(0, 0, 200, 200);
            var rect2 = new Rectangle(100, 100, 200, 200);
            var regions = new Rectangle[] { rect1, rect2 };

            // Initialize the barcode reader with support for all decode types
            using (var reader = new BarCodeReader(bitmap, DecodeType.AllSupportedTypes))
            {
                // Assign the bitmap and the target regions for multi‑region decoding
                reader.SetBarCodeImage(bitmap, regions);

                // Perform the barcode detection within the specified regions
                var results = reader.ReadBarCodes();

                // Collect report lines with details of each detected barcode
                var reportLines = new System.Collections.Generic.List<string>();
                foreach (var result in results)
                {
                    var rect = result.Region.Rectangle;
                    var quad = result.Region.Quadrangle;

                    reportLines.Add($"CodeType: {result.CodeTypeName}");
                    reportLines.Add($"CodeText: {result.CodeText}");
                    reportLines.Add($"Region Rectangle: {rect}");
                    reportLines.Add($"Region Quadrangle: {quad}");
                    reportLines.Add(string.Empty);
                }

                // Write the collected information to a text file
                string reportPath = "report.txt";
                File.WriteAllLines(reportPath, reportLines);
                Console.WriteLine($"Report written to {reportPath}");
            }
        }
    }
}