// Title: Barcode reading quality analysis and report generation
// Description: Demonstrates loading generated 1D barcode images, configuring high‑quality reading settings, extracting the reading quality metric, and producing a text report summarizing individual results and quality distribution.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with QualitySettings to evaluate barcode detection reliability. It shows typical use cases such as batch processing of images, adjusting ComplexBackground handling, and generating diagnostic reports—common tasks for developers needing to assess scanning performance in production environments.
// Prompt: Load a supported 1D or postal barcode image, set QualitySettings.NormalQuality, set ComplexBackground to ComplexBackgroundMode.Enabled, read barcodes, and generate a TXT report of reading quality distribution.
// Tags: barcode, 1d, reading-quality, report, txt, qualitysettings, complexbackground, aspose.barcode, barcodereader

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Sample program that generates barcode images, reads them with quality settings,
/// and creates a text report of the reading quality distribution.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Create a unique temporary folder for generated images and the report
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // --------------------------------------------------------------
        // Generate sample barcode images (Code128) and store their paths
        // --------------------------------------------------------------
        List<string> imageFiles = new List<string>();
        for (int i = 0; i < 5; i++)
        {
            string codeText = $"Sample{i}";
            string imagePath = Path.Combine(tempFolder, $"barcode{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
            imageFiles.Add(imagePath);
        }

        // --------------------------------------------------------------
        // Read each barcode image, apply quality settings, and capture the reading quality
        // --------------------------------------------------------------
        Dictionary<string, double> fileQualities = new Dictionary<string, double>();
        foreach (string file in imageFiles)
        {
            if (!File.Exists(file))
            {
                Console.WriteLine($"File not found: {file}");
                continue;
            }

            using (var reader = new BarCodeReader(file, DecodeType.AllSupportedTypes))
            {
                // Use normal quality and enable complex background handling
                reader.QualitySettings = QualitySettings.NormalQuality;
                reader.QualitySettings.ComplexBackground = ComplexBackgroundMode.Enabled;

                BarCodeResult[] results = reader.ReadBarCodes();
                if (results.Length > 0)
                {
                    // Assuming one barcode per image; store its reading quality
                    double quality = results[0].ReadingQuality;
                    fileQualities[file] = quality;
                }
                else
                {
                    // Indicate that no barcode was detected
                    fileQualities[file] = -1;
                }
            }
        }

        // --------------------------------------------------------------
        // Build the textual report content
        // --------------------------------------------------------------
        List<string> reportLines = new List<string>();
        reportLines.Add("Barcode Reading Quality Report");
        reportLines.Add($"Generated on: {DateTime.Now}");
        reportLines.Add(string.Empty);

        // Individual file results
        foreach (var kvp in fileQualities)
        {
            string fileName = Path.GetFileName(kvp.Key);
            string qualityText = kvp.Value >= 0 ? kvp.Value.ToString("F2") : "Not detected";
            reportLines.Add($"File: {fileName}, ReadingQuality: {qualityText}");
        }

        reportLines.Add(string.Empty);

        // --------------------------------------------------------------
        // Compute distribution of rounded quality values
        // --------------------------------------------------------------
        Dictionary<int, int> distribution = new Dictionary<int, int>();
        foreach (double q in fileQualities.Values)
        {
            if (q < 0) continue; // skip undetected barcodes
            int rounded = (int)Math.Round(q);
            if (!distribution.ContainsKey(rounded))
                distribution[rounded] = 0;
            distribution[rounded]++;
        }

        reportLines.Add("Quality Distribution (rounded):");
        foreach (var kvp in distribution)
        {
            reportLines.Add($"Quality {kvp.Key}: {kvp.Value} barcode(s)");
        }

        // --------------------------------------------------------------
        // Write the report to a text file in the temporary folder
        // --------------------------------------------------------------
        string reportPath = Path.Combine(tempFolder, "ReadingQualityReport.txt");
        File.WriteAllLines(reportPath, reportLines);

        Console.WriteLine($"Report generated at: {reportPath}");
    }
}