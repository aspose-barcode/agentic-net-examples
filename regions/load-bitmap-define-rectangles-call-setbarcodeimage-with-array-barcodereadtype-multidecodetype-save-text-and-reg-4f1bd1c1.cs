// Title: Multi-Region Barcode Decoding with Aspose.BarCode
// Description: Demonstrates loading a bitmap, defining multiple regions, and decoding several barcode symbologies in one image, then saving the results to a text report.
// Category-Description: This example belongs to the Aspose.BarCode image recognition category, showcasing how to use BarCodeReader with SetBarCodeImage and SetBarCodeReadType for multi‑decode operations. It covers key classes such as BarcodeGenerator, BarCodeReader, BarCodeResult, and Rectangle, typical for scenarios where multiple barcodes are present in different areas of a single image. Developers often need to extract codes from specific regions and record additional metadata like orientation.
// Prompt: Load bitmap, define Rectangles, call SetBarCodeImage with array, BarCodeReadType MultiDecodeType, save text and region angle to report.txt.
// Tags: code128, qr, datamatrix, multidecode, region, image, report, aspose.barcode, aspose.drawing

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates loading a bitmap, defining multiple regions, decoding multiple barcode types, and writing results to a report file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a sample barcode if needed, reads barcodes from defined regions, and writes a report.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary working directory for generated files
        string workDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define file paths for the barcode image and the output report
        string barcodePath = Path.Combine(workDir, "barcode.png");
        string reportPath = Path.Combine(workDir, "report.txt");

        // Generate a sample Code128 barcode image if it does not already exist
        if (!File.Exists(barcodePath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
            {
                generator.Save(barcodePath, BarCodeImageFormat.Png);
            }
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found.");
            return;
        }

        // Load the bitmap containing the barcode(s)
        using (var bitmap = new Bitmap(barcodePath))
        {
            // Define two example regions within the image to be scanned
            var rect1 = new Rectangle(0, 0, bitmap.Width / 2, bitmap.Height / 2);
            var rect2 = new Rectangle(bitmap.Width / 2, bitmap.Height / 2, bitmap.Width / 2, bitmap.Height / 2);
            var regions = new Rectangle[] { rect1, rect2 };

            // Initialize the barcode reader and configure it for the defined regions
            using (var reader = new BarCodeReader())
            {
                // Associate the bitmap and the region array with the reader
                reader.SetBarCodeImage(bitmap, regions);

                // Enable decoding for multiple symbologies (Code128, QR, DataMatrix)
                reader.SetBarCodeReadType(DecodeType.Code128, DecodeType.QR, DecodeType.DataMatrix);

                // Collect decoding results
                var results = new List<string>();
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    string line = $"CodeText: {result.CodeText}, Angle: {result.Region.Angle}";
                    results.Add(line);
                }

                // Write the collected results to the report file
                using (var writer = new StreamWriter(reportPath, false))
                {
                    foreach (var line in results)
                    {
                        writer.WriteLine(line);
                    }
                }

                Console.WriteLine($"Report written to: {reportPath}");
            }
        }
    }
}