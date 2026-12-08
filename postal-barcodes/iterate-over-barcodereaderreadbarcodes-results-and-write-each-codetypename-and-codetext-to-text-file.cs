// Title: Iterate BarCodeReader results and write each code type and text to a file
// Description: Demonstrates generating sample barcodes, reading them with BarCodeReader, and writing each detected symbology name and decoded text to a text file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to create barcode images and BarCodeReader to decode them. Developers commonly need to batch‑process images, extract barcode data, and persist results for reporting or downstream processing. The key API classes demonstrated are BarcodeGenerator, BarCodeReader, BarCodeResult, and related parameter objects.
// Prompt: Iterate over BarCodeReader.ReadBarCodes() results and write each CodeTypeName and CodeText to a text file.
// Tags: barcode, symbology, generation, recognition, file output, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Sample program that generates barcode images, reads them, and writes the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates sample barcodes, reads each image, and records the detected code type and text.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for generated images and result file
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarCodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define sample barcodes to generate (type, text, output file name)
        var samples = new List<(BaseEncodeType encode, string text, string fileName)>
        {
            (EncodeTypes.QR, "Sample QR Text", "qr.png"),
            (EncodeTypes.Code128, "1234567890", "code128.png")
        };

        // Collect full paths of generated image files
        var imageFiles = new List<string>();

        // Generate barcode images using BarcodeGenerator
        foreach (var sample in samples)
        {
            string imagePath = Path.Combine(tempFolder, sample.fileName);
            using (BarcodeGenerator generator = new BarcodeGenerator(sample.encode, sample.text))
            {
                // Set X-dimension to improve readability of the generated image
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
            imageFiles.Add(imagePath);
        }

        // Path of the text file that will contain the reading results
        string outputPath = Path.Combine(tempFolder, "results.txt");

        // Open a StreamWriter to write results; overwrite any existing file
        using (StreamWriter writer = new StreamWriter(outputPath, false))
        {
            // Process each generated image file
            foreach (string filePath in imageFiles)
            {
                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"File not found: {filePath}");
                    continue;
                }

                try
                {
                    // Initialize BarCodeReader for all supported barcode types
                    using (BarCodeReader reader = new BarCodeReader(filePath, DecodeType.AllSupportedTypes))
                    {
                        // Iterate over all detected barcodes in the image
                        foreach (BarCodeResult result in reader.ReadBarCodes())
                        {
                            // Write "CodeTypeName: CodeText" to the output file
                            writer.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                        }
                    }
                }
                catch (ArgumentException ex)
                {
                    // Handle cases where the image cannot be loaded or decoded
                    Console.WriteLine($"Failed to read '{filePath}': {ex.Message}");
                }
            }
        }

        Console.WriteLine($"Barcode reading completed. Results saved to: {outputPath}");
    }
}