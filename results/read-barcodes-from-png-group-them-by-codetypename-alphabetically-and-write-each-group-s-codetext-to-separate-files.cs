// Title: Read barcodes from PNG files, group by symbology, and export texts
// Description: Generates sample barcode images, reads them using Aspose.BarCode, groups decoded values by CodeTypeName, and writes each group's CodeText to separate text files.
// Category-Description: This example demonstrates common Aspose.BarCode operations such as barcode generation (BarcodeGenerator), barcode recognition (BarCodeReader), result handling (BarCodeResult), and file I/O. It is useful for developers who need to batch‑process images, categorize decoded data by symbology, and persist results. Typical use cases include inventory scanning, document processing, and analytics where grouping by barcode type is required.
// Prompt: Read barcodes from a PNG, group them by CodeTypeName alphabetically, and write each group's CodeText to separate files.
// Tags: barcode, symbology, read, generate, group, output, file, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating barcodes, reading them, grouping by symbology, and writing results to files.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample barcodes, reads them, groups decoded texts by <c>CodeTypeName</c>, and writes each group to a separate text file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Create a dedicated temporary folder for generated images and output
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define sample barcodes to generate (symbology and text)
        var samples = new List<(BaseEncodeType encode, string text)>
        {
            (EncodeTypes.QR, "SampleQR1"),
            (EncodeTypes.Code128, "ABC123"),
            (EncodeTypes.EAN13, "1234567890128")
        };

        var imagePaths = new List<string>();

        // Generate barcode images and collect their file paths
        foreach (var (encode, text) in samples)
        {
            string filePath = Path.Combine(tempDir, $"{encode}_{text}.png");
            using (BarcodeGenerator gen = new BarcodeGenerator(encode, text))
            {
                gen.Parameters.Barcode.XDimension.Pixels = 4f;
                gen.Save(filePath, BarCodeImageFormat.Png);
            }
            imagePaths.Add(filePath);
        }

        // Read barcodes from the generated images and group results by CodeTypeName
        var groups = new SortedDictionary<string, List<string>>();

        foreach (string imgPath in imagePaths)
        {
            if (!File.Exists(imgPath))
                continue;

            using (BarCodeReader reader = new BarCodeReader(imgPath, DecodeType.AllSupportedTypes))
            {
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    string typeName = result.CodeTypeName;
                    string codeText = result.CodeText;

                    if (!groups.ContainsKey(typeName))
                        groups[typeName] = new List<string>();

                    groups[typeName].Add(codeText);
                }
            }
        }

        // Prepare output directory for the grouped text files
        string outputDir = Path.Combine(tempDir, "Output");
        Directory.CreateDirectory(outputDir);

        // Write each group's CodeText values to a separate .txt file named after the symbology
        foreach (var kvp in groups)
        {
            string outFile = Path.Combine(outputDir, $"{kvp.Key}.txt");
            File.WriteAllLines(outFile, kvp.Value);
        }

        Console.WriteLine($"Processed {imagePaths.Count} images. Output written to: {outputDir}");
    }
}