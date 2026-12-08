// Title: Read Code128 Barcode from Multiple Regions in an Image
// Description: Demonstrates loading a bitmap, defining multiple rectangular regions, and using Aspose.BarCode to decode Code128 barcodes within those regions, then saving the results to a text report.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, showcasing how to work with BarcodeGenerator for creating barcodes and BarCodeReader for extracting them from specific image areas. Developers often need to scan barcodes that appear only in certain parts of a picture—such as receipts, labels, or composite images—using SetBarCodeImage with region arrays and SetBarCodeReadType to target a particular symbology. The snippet illustrates typical use cases like batch processing, region‑based detection, and result reporting.
// Prompt: Load bitmap, define Rectangles, call SetBarCodeImage with array, BarCodeReadType DecodeType, save text and region angle to report.txt.
// Tags: code128, barcode-reading, region-detection, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using System.Text;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode (if missing), reads it from
/// multiple defined regions of the image, and writes the detection results to a report file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define file paths for the barcode image and the output report.
        string barcodeImagePath = "barcode.png";
        string reportPath = "report.txt";

        // Generate a sample Code128 barcode image if it does not already exist.
        if (!File.Exists(barcodeImagePath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
            {
                generator.Save(barcodeImagePath, BarCodeImageFormat.Png);
            }
        }

        // Load the bitmap containing the barcode.
        using (var bitmap = new Bitmap(barcodeImagePath))
        {
            // Define two rectangles: one covering the whole image and another covering a central region.
            var rectFull = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
            var rectPartial = new Rectangle(bitmap.Width / 4, bitmap.Height / 4, bitmap.Width / 2, bitmap.Height / 2);

            // Create a barcode reader and configure it to scan the defined regions.
            using (var reader = new BarCodeReader())
            {
                // Assign the bitmap and the array of regions to be processed.
                reader.SetBarCodeImage(bitmap, new Rectangle[] { rectFull, rectPartial });

                // Restrict decoding to Code128 symbology.
                reader.SetBarCodeReadType(DecodeType.Code128);

                var sb = new StringBuilder();

                // Iterate through all detected barcodes and collect their details.
                foreach (var result in reader.ReadBarCodes())
                {
                    sb.AppendLine($"Type:{result.CodeTypeName}");
                    sb.AppendLine($"Text:{result.CodeText}");
                    sb.AppendLine($"Angle:{result.Region.Angle}");
                    var rect = result.Region.Rectangle;
                    sb.AppendLine($"Region Rectangle: X={rect.X}, Y={rect.Y}, Width={rect.Width}, Height={rect.Height}");
                    sb.AppendLine("---");
                }

                // Write the accumulated results to the report file.
                File.WriteAllText(reportPath, sb.ToString());
            }
        }
    }
}