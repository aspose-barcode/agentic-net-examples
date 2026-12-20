// Title: Barcode reading from bitmap with region and multi‑decode output
// Description: Demonstrates loading a bitmap, configuring BarCodeReader with a specific region, reading all supported barcodes, and writing the decoded text and angle to a report file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader, SetBarCodeImage, and the default multi‑decode mode to extract information from images. Typical use cases include batch processing of scanned documents, extracting barcode data and orientation for downstream workflows, and generating reports for verification. Developers often need to define image regions, handle multiple symbologies, and output results in a consumable format.
// Prompt: Load bitmap, instantiate BarCodeReader, call SetBarCodeImage with Rectangle, set BarCodeReadType to MultiDecodeType, save text and region angle to report.txt.
// Tags: barcode, recognition, bitmap, region, multidecode, report, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that reads barcodes from a bitmap image, extracts the decoded text
/// and the orientation angle of each barcode region, and writes the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Paths for the input image and the output report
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

        // Load the bitmap and create a BarCodeReader instance
        using (var bitmap = new Bitmap(imagePath))
        using (var reader = new BarCodeReader())
        {
            // Define a region that covers the entire image
            var region = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
            // Associate the bitmap and region with the reader
            reader.SetBarCodeImage(bitmap, region);

            // Read all supported barcodes in the defined region (default multi‑decode mode)
            var results = reader.ReadBarCodes();

            // Write each barcode's text and its region angle to the report file
            using (var writer = new StreamWriter(reportPath, false))
            {
                foreach (var result in results)
                {
                    writer.WriteLine($"{result.CodeText},{result.Region.Angle}");
                }
            }
        }

        // Inform the user that processing is complete
        Console.WriteLine("Processing completed. Report saved to " + reportPath);
    }
}