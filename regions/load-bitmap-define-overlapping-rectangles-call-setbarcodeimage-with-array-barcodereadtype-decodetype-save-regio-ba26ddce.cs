// Title: Decode overlapping barcode regions from a bitmap and generate a report
// Description: This example loads a generated Code128 barcode image, defines overlapping rectangular regions, decodes barcodes within those regions, and writes details such as region coordinates and angle to a text report.
// Category-Description: Demonstrates Aspose.BarCode region‑based decoding using SetBarCodeImage and SetBarCodeReadType. The example covers loading a bitmap, specifying multiple overlapping Rectangle objects, invoking the BarCodeReader to extract barcode data, and persisting the results. Ideal for developers needing to process specific areas of an image, handle multiple barcodes, or generate diagnostic reports.
// Prompt: Load bitmap, define overlapping Rectangles, call SetBarCodeImage with array, BarCodeReadType DecodeType, save region rectangle and angle to report.txt.
// Tags: barcode symbology, region decoding, code128, report generation, aspose.barcode, image processing, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates loading a bitmap, defining overlapping regions, decoding barcodes within those regions,
/// and writing the decoded information along with region details to a text report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode image, reads it using overlapping rectangles,
    /// and creates a report file with the decoding results.
    /// </summary>
    static void Main()
    {
        // ----------------------------------------------------------------------
        // Create a temporary working directory for the generated image and report
        // ----------------------------------------------------------------------
        string workDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // --------------------------------------------------------------
        // Define file paths for the barcode image and the output report
        // --------------------------------------------------------------
        string barcodePath = Path.Combine(workDir, "barcode.png");
        string reportPath = Path.Combine(workDir, "report.txt");

        // --------------------------------------------------------------
        // Generate a simple Code128 barcode and save it as a PNG file
        // --------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------
        // Verify that the barcode image was created successfully
        // --------------------------------------------------------------
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // --------------------------------------------------------------
        // Load the generated bitmap for reading
        // --------------------------------------------------------------
        using (var bitmap = new Bitmap(barcodePath))
        {
            // --------------------------------------------------------------
            // Define two overlapping rectangles that will be used as read regions
            // --------------------------------------------------------------
            var rect1 = new Rectangle(0, 0, 200, 100);
            var rect2 = new Rectangle(50, 30, 200, 100); // overlaps rect1

            // --------------------------------------------------------------
            // Initialize the barcode reader, assign the image and regions,
            // and specify the barcode type to decode
            // --------------------------------------------------------------
            using (var reader = new BarCodeReader())
            {
                reader.SetBarCodeImage(bitmap, new Rectangle[] { rect1, rect2 });
                reader.SetBarCodeReadType(DecodeType.Code128);

                // --------------------------------------------------------------
                // Perform the decoding operation for the defined regions
                // --------------------------------------------------------------
                var results = reader.ReadBarCodes();

                // --------------------------------------------------------------
                // Write decoding results, including region rectangle and angle, to the report file
                // --------------------------------------------------------------
                using (var writer = new StreamWriter(reportPath, false))
                {
                    foreach (var result in results)
                    {
                        var regionRect = result.Region.Rectangle;
                        writer.WriteLine($"CodeType: {result.CodeTypeName}");
                        writer.WriteLine($"CodeText: {result.CodeText}");
                        writer.WriteLine($"Region Rectangle: X={regionRect.X}, Y={regionRect.Y}, Width={regionRect.Width}, Height={regionRect.Height}");
                        writer.WriteLine($"Angle: {result.Region.Angle}");
                        writer.WriteLine("---");
                    }
                }
            }
        }

        // --------------------------------------------------------------
        // Inform the user where the report has been saved
        // --------------------------------------------------------------
        Console.WriteLine($"Report written to: {reportPath}");
    }
}