// Title: QR Code Generation and Strong-Quality Reading Demo
// Description: Demonstrates generating a QR barcode, reading it, and automatically accepting data when the reading quality is 100 (strong).
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating QR codes and BarCodeReader for decoding them, highlighting how to evaluate ReadingQuality to decide acceptance. Developers working with barcode scanning often need to filter results based on quality metrics, making this pattern common in validation workflows.
// Prompt: Treat ReadingQuality 100 as strong and automatically accept the decoded data without additional verification.
// Tags: qr, barcode generation, barcode recognition, readingquality, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates QR code generation, reading, and quality‑based acceptance using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a QR code, reads it, and prints acceptance based on reading quality.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store the barcode image
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "sample.png");

        // Generate a QR barcode image with the text "HelloWorld"
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "HelloWorld"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Read the barcode from the generated image and evaluate its reading quality
        using (var reader = new BarCodeReader(barcodePath, DecodeType.QR))
        {
            BarCodeResult[] results = reader.ReadBarCodes();
            foreach (BarCodeResult result in results)
            {
                // Accept the result automatically when quality is 100 (strong)
                if (result.ReadingQuality == 100)
                {
                    Console.WriteLine($"Accepted (Strong quality): {result.CodeText}");
                }
                else
                {
                    Console.WriteLine($"Rejected (Quality {result.ReadingQuality}): {result.CodeText}");
                }
            }
        }

        // Clean up temporary files and directory
        try
        {
            if (File.Exists(barcodePath))
                File.Delete(barcodePath);
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
        catch
        {
            // Ignored – cleanup failures should not crash the program
        }
    }
}