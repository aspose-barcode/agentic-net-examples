// Title: Read Barcodes from Specified Regions in an Image
// Description: Demonstrates loading a bitmap, defining multiple rectangular regions, and decoding QR and Code128 barcodes within those regions using Aspose.BarCode.
// Category-Description: This example belongs to the barcode recognition category of Aspose.BarCode, illustrating how to limit scanning to specific image areas for performance or accuracy. It uses the BarCodeReader class together with DecodeType enumeration to target particular symbologies, and BarCodeResult to retrieve decoded text and region data. Developers often need region‑based scanning when processing forms, labels, or composite images containing several barcodes.
// Prompt: Load bitmap, define Rectangles, call SetBarCodeImage with array, BarCodeReadType DecodeType, save text and region rectangle to report.txt.
// Tags: barcode recognition, region scanning, qr, code128, aspose.barcode, c#, image processing, report generation

using System;
using System.IO;
using Aspose.Drawing;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode;

/// <summary>
/// Example program that reads QR and Code128 barcodes from predefined rectangular regions in an image file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the image, defines regions, configures the reader, extracts barcodes, and writes a text report.
    /// </summary>
    static void Main()
    {
        // Path to the source image containing barcodes
        string imagePath = "sample.png";

        // Verify that the image file exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the bitmap from the file
        using (Bitmap bitmap = new Bitmap(imagePath))
        {
            // Define the rectangular areas to be scanned
            Rectangle rect1 = new Rectangle(0, 0, 200, 200);
            Rectangle rect2 = new Rectangle(200, 200, 200, 200);
            Rectangle[] regions = new Rectangle[] { rect1, rect2 };

            // Initialize the barcode reader
            using (BarCodeReader reader = new BarCodeReader())
            {
                // Assign the bitmap and the regions to the reader
                reader.SetBarCodeImage(bitmap, regions);

                // Specify which barcode symbologies to look for (QR and Code128)
                reader.SetBarCodeReadType(DecodeType.QR, DecodeType.Code128);

                // Perform the recognition operation
                BarCodeResult[] results = reader.ReadBarCodes();

                // Write the decoded information and region coordinates to a report file
                using (StreamWriter writer = new StreamWriter("report.txt", false))
                {
                    foreach (BarCodeResult result in results)
                    {
                        var rect = result.Region.Rectangle;
                        writer.WriteLine($"{result.CodeTypeName}:{result.CodeText} Region: X={rect.X}, Y={rect.Y}, Width={rect.Width}, Height={rect.Height}");
                    }
                }

                // Inform the user about the processing outcome
                Console.WriteLine($"Processed {results.Length} barcode(s). Report saved to report.txt.");
            }
        }
    }
}