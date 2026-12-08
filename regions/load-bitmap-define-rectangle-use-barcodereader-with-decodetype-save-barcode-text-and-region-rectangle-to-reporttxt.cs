using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

class Program
{
    static void Main()
    {
        // Create a unique temporary folder
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Paths for the generated barcode image and the report
        string barcodePath = Path.Combine(tempFolder, "barcode.png");
        string reportPath = Path.Combine(tempFolder, "report.txt");

        // Generate a simple Code128 barcode image
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify the image file exists
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Load the bitmap
        using (var bitmap = new Bitmap(barcodePath))
        {
            // Define a rectangle covering the whole image
            var regionRect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);

            // Create a BarCodeReader with the bitmap, region, and specific decode type
            using (var reader = new BarCodeReader(bitmap, regionRect, DecodeType.Code128))
            {
                // Read barcodes
                BarCodeResult[] results = reader.ReadBarCodes();

                // Prepare report content
                using (var writer = new StreamWriter(reportPath, false))
                {
                    foreach (BarCodeResult result in results)
                    {
                        // Get barcode text
                        string codeText = result.CodeText ?? string.Empty;

                        // Get region rectangle
                        var rect = result.Region.Rectangle;
                        string rectInfo = $"X={rect.X}, Y={rect.Y}, Width={rect.Width}, Height={rect.Height}";

                        // Write to report
                        writer.WriteLine($"{codeText}\t{rectInfo}");
                    }
                }
            }
        }

        Console.WriteLine($"Report written to: {reportPath}");
    }
}