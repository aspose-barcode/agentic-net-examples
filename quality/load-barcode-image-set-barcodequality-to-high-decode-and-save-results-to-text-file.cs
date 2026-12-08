// Title: Decode a High-Quality Barcode Image and Save Results to Text
// Description: This example loads a generated barcode image, sets the reader's quality to high, decodes the barcode, and writes the decoded information to a text file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition with high-quality settings. It uses BarCodeReader, BarcodeQualityMode, and StreamWriter to extract barcode data, a common task for developers integrating barcode scanning into .NET applications. The example shows how to configure quality, read multiple barcodes, and persist results, useful for batch processing or logging scenarios.
// Prompt: Load a barcode image, set BarcodeQuality to High, decode, and save results to a text file.
// Tags: barcode, decode, high-quality, text-output, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

namespace BarcodeDecodeSample
{
    /// <summary>
    /// Demonstrates loading a barcode image, applying high-quality decoding, and saving results to a text file.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point of the sample. Generates a barcode, reads it with high quality, and writes the decoding results to a file.
        /// </summary>
        static void Main()
        {
            // Create a unique temporary folder for the sample files
            string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempFolder);

            // Define paths for the generated barcode image and the result text file
            string barcodePath = Path.Combine(tempFolder, "sample.png");
            string resultPath = Path.Combine(tempFolder, "result.txt");

            // Generate a sample Code128 barcode image and save it as PNG
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
            {
                generator.Save(barcodePath, BarCodeImageFormat.Png);
            }

            // Verify that the barcode image was successfully created
            if (!File.Exists(barcodePath))
            {
                Console.WriteLine("Failed to create barcode image.");
                return;
            }

            // Open the barcode image with a reader and set the quality to High for better decoding accuracy
            using (var reader = new BarCodeReader(barcodePath))
            {
                reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.High;

                // Open a StreamWriter to write decoding results to the text file
                using (var writer = new StreamWriter(resultPath, false))
                {
                    // Iterate through all detected barcodes and write their details
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        writer.WriteLine($"CodeType: {result.CodeTypeName}");
                        writer.WriteLine($"CodeText: {result.CodeText}");
                        writer.WriteLine($"Confidence: {result.Confidence}");
                        writer.WriteLine($"ReadingQuality: {result.ReadingQuality}");
                        writer.WriteLine();
                    }
                }
            }

            // Inform the user where the results have been saved
            Console.WriteLine($"Decoding results saved to: {resultPath}");
        }
    }
}