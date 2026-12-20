// Title: Load bitmap, set barcode region, decode and save results
// Description: Demonstrates loading a generated QR barcode image, defining a rectangle region, decoding the barcode, and writing the decoded text and quadrangle to a report file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to create a barcode image, BarCodeReader with DecodeType to recognize barcodes in a bitmap, and how to specify a custom image region for scanning. Developers working on image‑based barcode scanning, batch processing, or custom region detection will find these APIs essential for building robust barcode solutions.
// Prompt: Load bitmap, define Rectangle, call SetBarCodeImage, set BarCodeReadType to DecodeType, save text and region quadrangle to report.txt.
// Tags: barcode, qr, decode, generation, recognition, image, region, report, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a QR barcode, reads it from a bitmap,
/// and writes the decoded information along with the barcode region to a text report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary working folder to store the generated image and report.
        string workFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // Define file paths for the barcode image and the output report.
        string imagePath = Path.Combine(workFolder, "sample.png");
        string reportPath = Path.Combine(workFolder, "report.txt");

        // Generate a sample QR barcode image and save it as PNG.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "SampleText"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image was created successfully.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Load the generated bitmap from file.
        using (Bitmap bitmap = new Bitmap(imagePath))
        {
            // Define a rectangle that covers the entire bitmap.
            Rectangle rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);

            // Initialize a barcode reader that can decode all supported types.
            using (var reader = new BarCodeReader(bitmap, DecodeType.AllSupportedTypes))
            {
                // Set the bitmap and the region to be scanned.
                reader.SetBarCodeImage(bitmap, rect);

                // Open a StreamWriter to create the report file.
                using (var writer = new StreamWriter(reportPath, false))
                {
                    // Iterate through all detected barcodes.
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        // Write the barcode type, decoded text, and quadrangle coordinates.
                        string line = $"{result.CodeTypeName}:{result.CodeText} Quadrangle:{result.Region.Quadrangle}";
                        writer.WriteLine(line);
                    }
                }
            }
        }

        // Inform the user where the report has been saved.
        Console.WriteLine($"Report written to: {reportPath}");
    }
}