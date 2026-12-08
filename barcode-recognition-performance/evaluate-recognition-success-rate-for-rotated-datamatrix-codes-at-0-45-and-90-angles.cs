// Title: DataMatrix Rotation Recognition Success Rate Evaluation
// Description: Demonstrates generating DataMatrix barcodes rotated at 0°, 45°, and 90°, then measuring the recognition success rate using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating rotated DataMatrix symbols and BarCodeReader for decoding them. Typical use cases include testing scanner robustness, validating image preprocessing pipelines, and benchmarking recognition algorithms across different orientations. Developers working with barcode imaging often need to generate test assets, apply transformations, and programmatically assess decoding performance using key API classes such as BarcodeGenerator, BarCodeReader, EncodeTypes, and DecodeType.
// Prompt: Evaluate recognition success rate for rotated DataMatrix codes at 0°, 45°, and 90° angles.
// Tags: datamatrix, rotation, recognition, barcode, generation, aspose.barcode, image, png

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates rotated DataMatrix barcodes, decodes them, and reports the recognition success rate for each rotation angle.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates temporary images, runs recognition, and outputs success statistics.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for generated images
        string tempFolder = Path.Combine(Path.GetTempPath(), "DataMatrixRotationTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define rotation angles to test
        float[] angles = new float[] { 0f, 45f, 90f };
        // Number of barcodes to generate per angle
        int barcodesPerAngle = 5;

        // Store generated file paths grouped by rotation angle
        var filesByAngle = new Dictionary<float, List<string>>();

        // ------------------------------------------------------------
        // Barcode generation loop
        // ------------------------------------------------------------
        foreach (float angle in angles)
        {
            var fileList = new List<string>();
            for (int i = 0; i < barcodesPerAngle; i++)
            {
                // Unique text for each barcode instance
                string codeText = $"DM{angle}_{i}";
                // Target file path for the PNG image
                string filePath = Path.Combine(tempFolder, $"DataMatrix_{angle}_{i}.png");

                // Generate the DataMatrix barcode with the specified rotation
                using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, codeText))
                {
                    generator.Parameters.RotationAngle = angle;
                    generator.Save(filePath, BarCodeImageFormat.Png);
                }

                fileList.Add(filePath);
            }
            filesByAngle[angle] = fileList;
        }

        // ------------------------------------------------------------
        // Recognition and success-rate evaluation
        // ------------------------------------------------------------
        Console.WriteLine("Recognition Success Rate for Rotated DataMatrix Codes:");
        foreach (float angle in angles)
        {
            int successCount = 0;
            var fileList = filesByAngle[angle];

            foreach (string file in fileList)
            {
                if (!File.Exists(file))
                {
                    Console.WriteLine($"File not found: {file}");
                    continue;
                }

                // Use DataMatrix decode type for reading
                BaseDecodeType decodeType = DecodeType.DataMatrix;
                using (var reader = new BarCodeReader(file, decodeType))
                {
                    BarCodeResult[] results = reader.ReadBarCodes();
                    bool success = results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText);
                    if (success) successCount++;
                }
            }

            double successRate = (double)successCount / barcodesPerAngle * 100.0;
            Console.WriteLine($"Angle {angle}°: {successCount}/{barcodesPerAngle} ({successRate:F1}%)");
        }

        // Optional cleanup: delete the temporary folder and its contents
        // Directory.Delete(tempFolder, true);
    }
}