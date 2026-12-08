// Title: Read barcode from bitmap using defined region and save results
// Description: Demonstrates loading a bitmap, defining a rectangle region, decoding a Code128 barcode, and writing the decoded text and angle to a report file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases key API classes such as BarcodeGenerator, BarCodeReader, SetBarCodeImage, and SetBarCodeReadType. Typical use cases include validating barcodes in images, extracting barcode data from specific image regions, and generating reports for further processing. Developers working with barcode imaging often need to generate barcodes, read them from various sources, and capture metadata like orientation.
// Prompt: Load bitmap, define Rectangle, call SetBarCodeImage, set BarCodeReadType to DecodeType, save text and region angle to report.txt.
// Tags: barcode, code128, decode, region, report, aspose.barcode, generation, recognition, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code128 barcode, reads it from a bitmap within a specified region,
/// and writes the decoded text and region angle to a report file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode image, reads it using a defined rectangle,
    /// and outputs the results to a text report.
    /// </summary>
    static void Main()
    {
        // Prepare temporary file paths
        string tempImagePath = Path.Combine(Path.GetTempPath(), "temp_barcode.png");
        string reportPath = Path.Combine(Directory.GetCurrentDirectory(), "report.txt");

        // Generate a sample Code128 barcode image and save it to a temporary file
        string sampleCode = "1234567890";
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, sampleCode))
        {
            using (Bitmap bmp = generator.GenerateBarCodeImage())
            {
                bmp.Save(tempImagePath, ImageFormat.Png);
            }
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(tempImagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Load the bitmap and define a rectangle that covers the entire image
        using (Bitmap bmp = new Bitmap(tempImagePath))
        {
            Rectangle region = new Rectangle(0, 0, bmp.Width, bmp.Height);

            // Initialize the barcode reader
            using (BarCodeReader reader = new BarCodeReader())
            {
                // Assign the bitmap and the region to the reader
                reader.SetBarCodeImage(bmp, region);
                // Restrict decoding to Code128 symbology
                reader.SetBarCodeReadType(DecodeType.Code128);

                // Open the report file for writing
                using (StreamWriter writer = new StreamWriter(reportPath, false))
                {
                    // Iterate through all detected barcodes and write their text and angle
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        string line = $"CodeText: {result.CodeText}, Angle: {result.Region.Angle}";
                        writer.WriteLine(line);
                    }
                }
            }
        }

        // Attempt to delete the temporary image file; ignore any errors
        try
        {
            File.Delete(tempImagePath);
        }
        catch
        {
            // Cleanup errors are non‑critical
        }

        // Inform the user where the report was saved
        Console.WriteLine($"Report written to: {reportPath}");
    }
}