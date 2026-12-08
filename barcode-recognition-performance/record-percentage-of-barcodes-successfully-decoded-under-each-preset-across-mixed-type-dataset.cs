// Title: Barcode Generation and Decoding with Quality Presets
// Description: This example creates barcode images of several symbologies and evaluates the decoding success rate using different Aspose.BarCode quality presets.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition APIs, focusing on the QualitySettings class to balance performance and accuracy. Typical scenarios include batch processing of mixed‑type barcodes where developers need to benchmark preset configurations for optimal decoding rates. This example belongs to the barcode generation and recognition category, useful for performance testing and quality tuning.
// Prompt: Record the percentage of barcodes successfully decoded under each preset across a mixed‑type dataset.
// Tags: barcode, generation, recognition, qualitysettings, aspose.barcode, png, decode, preset

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to generate a set of barcodes, decode them with various
/// quality presets, and report the success percentage for each preset.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates barcodes, decodes them using
    /// different <see cref="QualitySettings"/> presets, and prints the
    /// decoding success rates.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for generated barcode images.
        string tempFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the barcode specifications to be generated.
        var barcodeSpecs = new List<(BaseEncodeType encode, string text, string fileName)>
        {
            (EncodeTypes.Code128, "CODE128TEST", "code128.png"),
            (EncodeTypes.QR, "QRTEST123", "qr.png"),
            (EncodeTypes.DataMatrix, "DMTEST456", "datamatrix.png"),
            (EncodeTypes.Aztec, "AZTECTEST789", "aztec.png"),
            (EncodeTypes.Pdf417, "PDF417TEST", "pdf417.png")
        };

        // Generate barcode images and collect their file paths.
        var generatedFiles = new List<string>();
        foreach (var spec in barcodeSpecs)
        {
            string filePath = Path.Combine(tempFolder, spec.fileName);
            using (var generator = new BarcodeGenerator(spec.encode, spec.text))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            generatedFiles.Add(filePath);
        }

        // Define the recognition presets to be tested.
        var presets = new List<(string name, QualitySettings preset, bool allowIncorrect)>
        {
            ("HighPerformance", QualitySettings.HighPerformance, false),
            ("NormalQuality", QualitySettings.NormalQuality, false),
            ("HighQuality", QualitySettings.HighQuality, false),
            ("MaxQuality", QualitySettings.MaxQuality, false),
            ("MaxQuality_AllowIncorrect", QualitySettings.MaxQuality, true)
        };

        // Use a decode type that supports all symbologies generated above.
        BaseDecodeType decodeAll = DecodeType.AllSupportedTypes;

        Console.WriteLine($"Total barcodes generated: {generatedFiles.Count}");
        Console.WriteLine();

        // Iterate over each preset, decode all generated barcodes, and count successes.
        foreach (var presetInfo in presets)
        {
            int successCount = 0;

            foreach (string file in generatedFiles)
            {
                if (!File.Exists(file))
                {
                    Console.WriteLine($"File not found: {file}");
                    continue;
                }

                try
                {
                    using (var reader = new BarCodeReader(file, decodeAll))
                    {
                        // Apply the current quality preset.
                        reader.QualitySettings = presetInfo.preset;

                        // Optionally allow incorrect barcodes for the last preset.
                        if (presetInfo.allowIncorrect)
                        {
                            reader.QualitySettings.AllowIncorrectBarcodes = true;
                        }

                        // Perform the decoding.
                        BarCodeResult[] results = reader.ReadBarCodes();

                        // Count as success if at least one result with non‑empty text is returned.
                        if (results != null && results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText))
                        {
                            successCount++;
                        }
                    }
                }
                catch (ArgumentException)
                {
                    // Image loading failed; report and skip this file.
                    Console.WriteLine($"Warning: Unable to load image {file}");
                }
            }

            // Calculate and display the success percentage for the current preset.
            double percentage = (double)successCount / generatedFiles.Count * 100.0;
            Console.WriteLine($"{presetInfo.name}: {successCount}/{generatedFiles.Count} successfully decoded ({percentage:F2}%)");
        }

        // Clean up the temporary folder containing generated images.
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Suppress any cleanup errors (e.g., file locks).
        }
    }
}