// Title: Read barcode from bitmap region and generate report
// Description: Demonstrates loading a bitmap, defining a rectangular region, using SetBarCodeImage to read barcodes, and writing the decoded text with region data to a text file.
// Category-Description: This example belongs to the Aspose.BarCode image recognition category. It showcases how to generate a barcode image with BarcodeGenerator, load the image as a Bitmap, define specific regions, and use BarCodeReader.SetBarCodeImage for region‑based barcode detection. Typical use cases include processing scanned documents, extracting barcodes from specific areas, and reporting results. Developers often work with BarcodeGenerator, BarCodeReader, BarCodeResult, and related drawing classes for such tasks.
// Prompt: Load bitmap, create Rectangle regions, use SetBarCodeImage, read barcodes, and save barcode text with region data to report.txt.
// Tags: barcode, generation, recognition, region, setbarcodeimage, report, png, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates loading a bitmap, defining a region, reading barcodes from that region,
/// and writing the results (code text, symbology, and region data) to a report file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode image, reads it using a defined region,
    /// and creates a text report with the decoded information.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare temporary directory and file paths for the barcode image and report.
        // --------------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "sample.png");
        string reportPath = Path.Combine(tempDir, "report.txt");

        // --------------------------------------------------------------------
        // Generate a sample Code128 barcode and save it as a PNG file.
        // --------------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Verify that the barcode image was created successfully.
        // --------------------------------------------------------------------
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // Load the bitmap and define a region that covers the entire image.
        // --------------------------------------------------------------------
        using (Bitmap bitmap = new Bitmap(barcodePath))
        {
            Rectangle fullRegion = new Rectangle(0, 0, bitmap.Width, bitmap.Height);

            // ----------------------------------------------------------------
            // Create a BarCodeReader, set the image with the defined region,
            // and read any barcodes present in that region.
            // ----------------------------------------------------------------
            using (BarCodeReader reader = new BarCodeReader())
            {
                reader.SetBarCodeImage(bitmap, fullRegion);
                BarCodeResult[] results = reader.ReadBarCodes();

                // ----------------------------------------------------------------
                // Write the detection results to a text report file.
                // ----------------------------------------------------------------
                using (StreamWriter writer = new StreamWriter(reportPath, false))
                {
                    foreach (BarCodeResult result in results)
                    {
                        var bounds = result.Region.Rectangle;
                        writer.WriteLine($"CodeText: {result.CodeText}");
                        writer.WriteLine($"Symbology: {result.CodeTypeName}");
                        writer.WriteLine($"Region: X={bounds.X}, Y={bounds.Y}, Width={bounds.Width}, Height={bounds.Height}, Angle={result.Region.Angle}");
                        writer.WriteLine("---");
                    }
                }
            }
        }

        // --------------------------------------------------------------------
        // Inform the user where the report has been saved.
        // --------------------------------------------------------------------
        Console.WriteLine($"Report written to: {reportPath}");
    }
}