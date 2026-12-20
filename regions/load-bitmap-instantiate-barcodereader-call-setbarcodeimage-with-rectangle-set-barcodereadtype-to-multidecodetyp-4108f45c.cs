// Title: Read multiple barcodes from a bitmap region and generate a text report
// Description: Demonstrates loading a bitmap, configuring BarCodeReader with a specific region, decoding all supported barcode types, and writing the decoded text and quadrangle coordinates to a report file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to use BarCodeReader with SetBarCodeImage and region-based decoding. It highlights key API classes such as BarcodeGenerator, BarCodeReader, DecodeType, and BarCodeResult, which developers commonly use for batch barcode scanning, region-specific reads, and reporting results in .NET applications.
// Prompt: Load bitmap, instantiate BarCodeReader, call SetBarCodeImage with Rectangle, set BarCodeReadType to MultiDecodeType, save text and region quadrangle to report.txt.
// Tags: code128, multidecode, text-output, barcodegenerator, barcodereader, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Sample program that generates a Code128 barcode, reads it using BarCodeReader, and writes results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a barcode image, reads it within a defined region, and creates a report containing decoded text and quadrangle data.
    /// </summary>
    static void Main()
    {
        // Create a temporary directory for the sample files
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeSample");
        Directory.CreateDirectory(tempDir);

        // Define the path for the generated barcode image
        string barcodePath = Path.Combine(tempDir, "sample.png");

        // Generate a Code128 barcode and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Load the generated bitmap
        using (Bitmap bitmap = new Bitmap(barcodePath))
        {
            // Define the region to scan (entire image)
            Rectangle region = new Rectangle(0, 0, bitmap.Width, bitmap.Height);

            // Initialize BarCodeReader to decode all supported barcode types
            using (BarCodeReader reader = new BarCodeReader(bitmap, DecodeType.AllSupportedTypes))
            {
                // Set the image and the region for scanning
                reader.SetBarCodeImage(bitmap, region);

                // Perform the barcode reading operation
                BarCodeResult[] results = reader.ReadBarCodes();

                // Prepare the path for the report file
                string reportPath = Path.Combine(tempDir, "report.txt");

                // Write each decoded result to the report
                using (StreamWriter writer = new StreamWriter(reportPath, false))
                {
                    foreach (BarCodeResult result in results)
                    {
                        string line = $"CodeType:{result.CodeTypeName} CodeText:{result.CodeText} Quadrangle:{result.Region.Quadrangle}";
                        writer.WriteLine(line);
                    }
                }

                Console.WriteLine($"Report written to: {reportPath}");
            }
        }
    }
}