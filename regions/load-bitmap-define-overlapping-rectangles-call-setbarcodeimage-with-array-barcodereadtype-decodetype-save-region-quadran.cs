// Title: Decode Multiple Barcodes from Overlapping Regions in an Image
// Description: Demonstrates loading a bitmap, defining overlapping rectangular regions, decoding specific barcode symbologies within those regions, and writing detailed results to a text report.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, showcasing how to use BarCodeReader with SetBarCodeImage and SetBarCodeReadType to process selected image regions. Typical use cases include scanning documents where barcodes appear in known areas, handling overlapping zones, and extracting only required symbologies. Developers often need to limit decoding to certain regions and types to improve performance and accuracy.
// Prompt: Load bitmap, define overlapping Rectangles, call SetBarCodeImage with array, BarCodeReadType DecodeType, save region quadrangle and points to report.txt.
// Tags: barcode, recognition, overlapping regions, setbarcodeimage, decode, pdf417, qr, code128, report, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that loads an image, defines overlapping regions,
/// decodes selected barcode types within those regions, and writes a report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// </summary>
    static void Main()
    {
        // Paths for the source image and the output report
        string imagePath = "barcode_image.png";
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
            // Define two overlapping rectangles that will serve as target regions
            Rectangle rect1 = new Rectangle(0, 0, 200, 200);
            Rectangle rect2 = new Rectangle(100, 100, 200, 200);
            Rectangle[] regions = new Rectangle[] { rect1, rect2 };

            // Initialize the barcode reader
            using (BarCodeReader reader = new BarCodeReader())
            {
                // Associate the bitmap and the target regions with the reader
                reader.SetBarCodeImage(bitmap, regions);

                // Specify which barcode symbologies to decode
                reader.SetBarCodeReadType(DecodeType.Pdf417, DecodeType.QR, DecodeType.Code128);

                // Perform the decoding operation
                BarCodeResult[] results = reader.ReadBarCodes();

                // Write detailed detection results to the report file
                using (StreamWriter writer = new StreamWriter(reportPath, false))
                {
                    writer.WriteLine($"Total barcodes detected: {results.Length}");
                    foreach (BarCodeResult result in results)
                    {
                        writer.WriteLine($"CodeType: {result.CodeTypeName}");
                        writer.WriteLine($"CodeText: {result.CodeText}");
                        writer.WriteLine($"Quadrangle: {result.Region.Quadrangle}");
                        writer.WriteLine($"Rectangle: {result.Region.Rectangle}");
                        writer.Write("Points: ");
                        foreach (Point pt in result.Region.Points)
                        {
                            writer.Write($"{pt} ");
                        }
                        writer.WriteLine();
                        writer.WriteLine($"Angle: {result.Region.Angle}");
                        writer.WriteLine();
                    }
                }

                Console.WriteLine($"Report written to {reportPath}");
            }
        }
    }
}