// Title: Read barcode from bitmap region and save region details to a report
// Description: Demonstrates loading a generated barcode image, defining a rectangular region, using SetBarCodeImage to recognize barcodes, and writing each barcode's properties to a text report.
// Category-Description: This example belongs to the Aspose.BarCode image recognition category, showcasing how to work with Bitmap images, define custom Rectangle regions, and employ the BarCodeReader API to detect barcodes within specific areas. Typical use cases include processing scanned documents, extracting barcode data from sub‑images, and generating detailed logs for audit or debugging. Developers often need to combine BarcodeGenerator, BarCodeReader, and region handling classes to build end‑to‑end barcode workflows.
// Prompt: Load bitmap, create Rectangle regions, use SetBarCodeImage, read barcodes, and save all region properties to report.txt.
// Tags: barcode, code128, region, recognition, report, aspose.barcode, generation, reading, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates barcode generation, region‑based recognition, and reporting using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode, reads it from a defined rectangle, and writes detection details to a text file.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary directory for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define file paths for the generated barcode image and the final report
        string barcodePath = Path.Combine(tempDir, "barcode.png");
        string reportPath = Path.Combine(tempDir, "report.txt");

        // -----------------------------------------------------------------
        // 1. Generate a sample Code128 barcode image and save it as PNG
        // -----------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to generate barcode image.");
            return;
        }

        // ---------------------------------------------------------------
        // 2. Load the generated image into a Bitmap for region processing
        // ---------------------------------------------------------------
        using (var bitmap = new Bitmap(barcodePath))
        {
            // Define a rectangle that covers the entire bitmap
            var region = new Rectangle(0, 0, bitmap.Width, bitmap.Height);

            // -----------------------------------------------------------
            // 3. Initialize the barcode reader and set the image region
            // -----------------------------------------------------------
            using (var reader = new BarCodeReader())
            {
                reader.SetBarCodeImage(bitmap, region);

                // Read all barcodes found within the specified region
                var results = reader.ReadBarCodes();

                // -------------------------------------------------------
                // 4. Write each barcode's region properties to the report file
                // -------------------------------------------------------
                using (var writer = new StreamWriter(reportPath, false))
                {
                    int index = 1;
                    foreach (var result in results)
                    {
                        var bounds = result.Region.Rectangle;
                        writer.WriteLine($"Barcode {index}:");
                        writer.WriteLine($"  CodeText: {result.CodeText}");
                        writer.WriteLine($"  CodeType: {result.CodeTypeName}");
                        writer.WriteLine($"  Region X: {bounds.X}");
                        writer.WriteLine($"  Region Y: {bounds.Y}");
                        writer.WriteLine($"  Region Width: {bounds.Width}");
                        writer.WriteLine($"  Region Height: {bounds.Height}");
                        writer.WriteLine($"  Region Angle: {result.Region.Angle}");
                        writer.WriteLine();
                        index++;
                    }
                }
            }
        }

        // Inform the user where the report has been saved
        Console.WriteLine($"Report written to: {reportPath}");
    }
}