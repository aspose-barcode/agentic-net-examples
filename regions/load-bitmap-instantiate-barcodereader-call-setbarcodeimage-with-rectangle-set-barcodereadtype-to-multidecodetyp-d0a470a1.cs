// Title: Read Multiple Barcode Types from a Bitmap Region and Export Results
// Description: Demonstrates loading a bitmap, configuring BarCodeReader to decode several symbologies within a specified rectangle, and writing the decoded text and bounding box to a text report.
// Category-Description: This example belongs to the Aspose.BarCode reading category, showcasing how to use BarCodeReader, DecodeType, and related classes to recognize multiple barcode symbologies in a single image. Typical use cases include batch scanning, region‑based decoding, and generating reports for inventory or logistics applications. Developers often need to load images, limit scanning to a region, and extract both data and positional information.
// Prompt: Load bitmap, instantiate BarCodeReader, call SetBarCodeImage with Rectangle, set BarCodeReadType to MultiDecodeType, save text and region rectangle to report.txt.
// Tags: barcode, multi-decode, bitmap, region, report, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a temporary barcode image, reads multiple barcode types from a bitmap region,
/// and writes the decoded values and their locations to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it using BarCodeReader with multiple decode types,
    /// and creates a report file containing the decoded text and region coordinates.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary barcode image file path
        string tempImagePath = Path.Combine(Path.GetTempPath(), "temp_barcode.png");

        try
        {
            // -----------------------------------------------------------------
            // Generate a simple Code128 barcode and save it as a PNG image
            // -----------------------------------------------------------------
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
            {
                generator.Save(tempImagePath, BarCodeImageFormat.Png);
            }

            // Verify that the image was created successfully
            if (!File.Exists(tempImagePath))
            {
                Console.WriteLine("Failed to create temporary barcode image.");
                return;
            }

            // -----------------------------------------------------------------
            // Load the generated bitmap and define the region to be scanned
            // -----------------------------------------------------------------
            using (var bitmap = new Bitmap(tempImagePath))
            {
                // Example region: the entire image
                var region = new Rectangle(0, 0, bitmap.Width, bitmap.Height);

                // -----------------------------------------------------------------
                // Instantiate BarCodeReader with a set of DecodeType values (multi‑decode)
                // -----------------------------------------------------------------
                using (var reader = new BarCodeReader(bitmap, DecodeType.Pdf417, DecodeType.DataMatrix, DecodeType.QR, DecodeType.Code128))
                {
                    // Assign the bitmap and the region to the reader
                    reader.SetBarCodeImage(bitmap, region);

                    // Perform barcode detection within the specified region
                    var results = reader.ReadBarCodes();

                    // -----------------------------------------------------------------
                    // Write each decoded barcode text and its bounding rectangle to a report file
                    // -----------------------------------------------------------------
                    string reportPath = Path.Combine(Directory.GetCurrentDirectory(), "report.txt");
                    using (var writer = new StreamWriter(reportPath, false))
                    {
                        foreach (var result in results)
                        {
                            var rect = result.Region.Rectangle;
                            writer.WriteLine($"{result.CodeText}\t{rect.X},{rect.Y},{rect.Width},{rect.Height}");
                        }
                    }

                    Console.WriteLine($"Report written to {reportPath}");
                }
            }
        }
        finally
        {
            // -----------------------------------------------------------------
            // Clean up the temporary barcode image file
            // -----------------------------------------------------------------
            if (File.Exists(tempImagePath))
            {
                try { File.Delete(tempImagePath); } catch { }
            }
        }
    }
}