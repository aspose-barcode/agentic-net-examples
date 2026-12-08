// Title: DataMatrix XDimension Detection Accuracy Comparison
// Description: Demonstrates generating DataMatrix barcodes with XDimension set to 1 and 3 pixels and compares detection success using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating DataMatrix symbols and BarCodeReader for detecting them. Typical use cases include evaluating barcode readability under different rendering parameters, such as XDimension, which developers often adjust to meet printing or scanning requirements.
// Prompt: Compare detection accuracy of DataMatrix codes when XDimension is set to 1 versus 3 pixels.
// Tags: datamatrix, xdimension, detection, accuracy, generation, recognition, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates DataMatrix barcodes with different XDimension settings and evaluates detection accuracy.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates temporary barcodes, runs detection, and reports results.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for generated images
        string tempFolder = Path.Combine(Path.GetTempPath(), "DataMatrixXDimTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        const int sampleCount = 5;
        List<string> filesX1 = new List<string>();
        List<string> filesX3 = new List<string>();

        // Generate DataMatrix barcodes with XDimension 1 pixel and 3 pixels
        for (int i = 0; i < sampleCount; i++)
        {
            string codeText = "DM" + i.ToString("D2");

            // XDimension = 1 pixel
            string fileX1 = Path.Combine(tempFolder, $"dm_x1_{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, codeText))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 1f;
                generator.Save(fileX1, BarCodeImageFormat.Png);
            }
            filesX1.Add(fileX1);

            // XDimension = 3 pixels
            string fileX3 = Path.Combine(tempFolder, $"dm_x3_{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, codeText))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 3f;
                generator.Save(fileX3, BarCodeImageFormat.Png);
            }
            filesX3.Add(fileX3);
        }

        // Local function to evaluate detection success for a list of barcode images
        int EvaluateDetection(List<string> files)
        {
            int success = 0;
            foreach (string file in files)
            {
                if (!File.Exists(file))
                {
                    Console.WriteLine($"File not found: {file}");
                    continue;
                }

                // Use BarCodeReader to attempt decoding the DataMatrix barcode
                using (var reader = new BarCodeReader(file, DecodeType.DataMatrix))
                {
                    BarCodeResult[] results = reader.ReadBarCodes();
                    if (results != null && results.Length > 0)
                    {
                        success++;
                    }
                }
            }
            return success;
        }

        // Evaluate detection for both XDimension settings
        int successX1 = EvaluateDetection(filesX1);
        int successX3 = EvaluateDetection(filesX3);

        // Output the detection results
        Console.WriteLine($"XDimension 1 pixel: {successX1}/{sampleCount} barcodes detected.");
        Console.WriteLine($"XDimension 3 pixels: {successX3}/{sampleCount} barcodes detected.");

        // Cleanup temporary files and folder
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}