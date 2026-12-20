// Title: Read barcodes from specific regions of an image
// Description: This example loads a bitmap, defines two rectangular regions, and uses Aspose.BarCode's BarCodeReader to decode barcodes only within those areas. The decoded text and quadrangle coordinates are saved to a report file.
// Category-Description: Demonstrates region‑based barcode recognition using Aspose.BarCode for .NET. The example utilizes BarCodeReader, SetBarCodeImage, and BarCodeResult to process selected image sections, a common requirement when scanning forms, labels, or documents where barcodes appear in known locations. Developers often need to limit decoding to specific zones to improve performance and accuracy.
// Prompt: Load bitmap, define Rectangles, call SetBarCodeImage with array, BarCodeReadType DecodeType, save text and region quadrangle to report.txt.
// Tags: barcode, region, decode, aspose.barcode, setbarcodeimage, read, report, rectangle

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that demonstrates how to read barcodes from specific rectangular regions
/// of an image using Aspose.BarCode for .NET.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Loads an image, defines target regions, decodes barcodes within those regions,
    /// and writes the results (code text and quadrangle) to a report file.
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

        // Load the bitmap from the specified file
        using (Bitmap bitmap = new Bitmap(imagePath))
        {
            // Define the rectangular regions where barcodes are expected
            Rectangle rect1 = new Rectangle(0, 0, 200, 200);
            Rectangle rect2 = new Rectangle(250, 250, 200, 200);

            // Initialize the barcode reader
            using (BarCodeReader reader = new BarCodeReader())
            {
                // Assign the bitmap and the target regions to the reader
                reader.SetBarCodeImage(bitmap, new Rectangle[] { rect1, rect2 });

                // Optionally, you could restrict decoding to specific types:
                // reader.SetBarCodeReadType(DecodeType.AllSupportedTypes);

                // Perform the barcode detection within the defined regions
                BarCodeResult[] results = reader.ReadBarCodes();

                // Write the detection results to the report file
                using (StreamWriter writer = new StreamWriter(reportPath, false))
                {
                    foreach (BarCodeResult result in results)
                    {
                        writer.WriteLine($"CodeText: {result.CodeText}");
                        writer.WriteLine($"Quadrangle: {result.Region.Quadrangle}");
                    }
                }

                Console.WriteLine($"Report written to {reportPath}");
            }
        }
    }
}