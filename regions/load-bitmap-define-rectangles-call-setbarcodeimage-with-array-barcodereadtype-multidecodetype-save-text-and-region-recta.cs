// Title: Multi-region barcode detection and reporting using Aspose.BarCode
// Description: Demonstrates loading a bitmap, defining multiple rectangular regions, decoding several barcode symbologies within those regions, and writing the decoded text and region coordinates to a text report.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading category, showcasing the use of BarCodeReader with SetBarCodeImage for multi-region decoding. It highlights key classes such as BarcodeGenerator, BarCodeReader, DecodeType, and Rectangle, typical for scenarios where specific image areas need to be scanned for multiple barcode types. Developers often need to extract barcode data from defined zones and generate reports for further processing.
// Prompt: Load bitmap, define Rectangles, call SetBarCodeImage with array, BarCodeReadType MultiDecodeType, save text and region rectangle to report.txt.
// Tags: code128, qr, datamatrix, multidecode, region, txt, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that reads barcodes from specific regions of an image
/// and writes the decoded values along with region coordinates to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Paths for the source image and the output report
        string imagePath = "sample.png";
        string reportPath = "report.txt";

        // Ensure a sample barcode image exists; generate one if missing
        if (!File.Exists(imagePath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
            {
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // Load the bitmap from the file system
        using (var bitmap = new Bitmap(imagePath))
        {
            // Define two rectangular regions to scan for barcodes
            var rect1 = new Rectangle(0, 0, 200, 200);
            var rect2 = new Rectangle(200, 0, 200, 200);
            var regions = new Rectangle[] { rect1, rect2 };

            // Initialize the reader with the desired barcode symbologies
            using (var reader = new BarCodeReader(bitmap, DecodeType.Code128, DecodeType.QR, DecodeType.DataMatrix))
            {
                // Assign the bitmap and the target regions for multi-region decoding
                reader.SetBarCodeImage(bitmap, regions);

                // Perform the barcode reading operation
                var results = reader.ReadBarCodes();

                // Write each decoded result and its region coordinates to the report file
                using (var writer = new StreamWriter(reportPath, false))
                {
                    foreach (var result in results)
                    {
                        var r = result.Region.Rectangle;
                        writer.WriteLine($"{result.CodeText}\t{r.X}\t{r.Y}\t{r.Width}\t{r.Height}");
                    }
                }
            }
        }

        // Inform the user that processing has completed
        Console.WriteLine("Processing completed. Report saved to " + reportPath);
    }
}