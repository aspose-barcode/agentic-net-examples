// Title: Barcode Generation, Reading, and Quality Evaluation Example
// Description: Demonstrates generating a Code128 barcode, reading it, and evaluating the ReadingQuality property to identify moderate quality scans.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for decoding them. Developers often need to assess scan quality using the ReadingQuality property to trigger alerts or adjust processing logic, especially in automated scanning systems.
// Prompt: Map ReadingQuality values 1‑99 to moderate quality and trigger a warning log for each occurrence.
// Tags: barcode symbology, generation, recognition, readingquality, logging, code128, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates creating a barcode image, reading it back, and logging warnings for moderate reading quality.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it, evaluates ReadingQuality, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for the sample barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "sample.png");

        // Generate a simple Code128 barcode and save it as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Set the decode type to Code128 for reading the generated barcode
        BaseDecodeType decodeType = DecodeType.Code128;
        using (BarCodeReader reader = new BarCodeReader(barcodePath, decodeType))
        {
            // Iterate through all detected barcodes in the image
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                double quality = result.ReadingQuality;

                // Log a warning if the reading quality is in the moderate range (1‑99)
                if (quality >= 1 && quality <= 99)
                {
                    Console.WriteLine($"Warning: Moderate quality detected (ReadingQuality={quality}) for barcode type {result.CodeTypeName}");
                }
                else
                {
                    Console.WriteLine($"ReadingQuality={quality} for barcode type {result.CodeTypeName}");
                }
            }
        }

        // Clean up temporary files and directories
        try
        {
            if (File.Exists(barcodePath))
                File.Delete(barcodePath);
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program exit
        }
    }
}