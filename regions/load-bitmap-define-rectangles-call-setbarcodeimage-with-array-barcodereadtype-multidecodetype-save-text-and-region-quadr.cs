// Title: Multi-Region Barcode Detection and Reporting
// Description: Demonstrates loading a bitmap, defining multiple rectangular regions, decoding all supported barcode types within those regions, and writing the decoded text and quadrangle coordinates to a text report.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with multi‑decode mode and region‑specific scanning. It showcases key classes such as BarCodeReader, DecodeType, and Rectangle, which developers commonly use to process images containing multiple barcodes, limit scanning to specific areas, and extract positional information for further processing.
// Prompt: Load bitmap, define Rectangles, call SetBarCodeImage with array, BarCodeReadType MultiDecodeType, save text and region quadrangle to report.txt.
// Tags: barcode, multidecode, region, aspose.barcode, aspose.drawing, text report, quadrangle

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that reads barcodes from specific regions of an image
/// using Aspose.BarCode's multi‑decode functionality and writes a report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Loads an image, defines scanning regions, decodes barcodes, and saves results.
    /// </summary>
    static void Main()
    {
        // Path to the source bitmap containing barcodes
        string imagePath = "barcode.png";

        // Verify that the image file exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the bitmap from the specified file
        using (var bitmap = new Bitmap(imagePath))
        {
            // Define two rectangular regions to limit barcode scanning
            var rect1 = new Rectangle(0, 0, 300, 300);
            var rect2 = new Rectangle(300, 0, 300, 300);
            var regions = new Rectangle[] { rect1, rect2 };

            // Initialize the barcode reader with multi‑decode (all supported types)
            using (var reader = new BarCodeReader(bitmap, DecodeType.AllSupportedTypes))
            {
                // Assign the bitmap and the target regions to the reader
                reader.SetBarCodeImage(bitmap, regions);

                // Perform barcode detection within the defined regions
                var results = reader.ReadBarCodes();

                // Write the detection results to a text report
                using (var writer = new StreamWriter("report.txt"))
                {
                    foreach (var result in results)
                    {
                        writer.WriteLine($"CodeText: {result.CodeText}");
                        writer.WriteLine($"Quadrangle: {result.Region.Quadrangle}");
                    }
                }

                Console.WriteLine("Processing completed. Report saved to report.txt.");
            }
        }
    }
}