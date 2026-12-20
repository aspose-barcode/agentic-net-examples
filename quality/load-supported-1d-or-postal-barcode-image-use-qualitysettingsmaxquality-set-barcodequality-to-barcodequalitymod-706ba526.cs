// Title: Read barcodes with quality settings and export confidence data to CSV
// Description: This example generates several 1D and QR barcodes, reads them using maximum quality settings with low barcode quality mode, and creates a CSV file summarizing confidence and reading quality.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition with QualitySettings, covering generation, reading, and data export. It uses BarcodeGenerator, BarCodeReader, QualitySettings, and BarcodeResult classes—common tasks for developers needing high‑accuracy scans and reporting of barcode confidence metrics. Ideal for batch processing and analytics scenarios.
// Prompt: Load a supported 1D or postal barcode image, use QualitySettings.MaxQuality, set BarcodeQuality to BarcodeQualityMode.Low, read barcodes, and generate a summary CSV of confidence and quality.
// Tags: barcode, read, quality, csv, aspose.barcode, barcodegeneration, barcoderecognition, qualitysettings, barcodequalitymode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example that generates sample barcodes, reads them with specific quality settings,
/// and writes a CSV summary containing confidence and reading quality information.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, recognition, and CSV export.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for generated images and the CSV report
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define a list of sample barcodes to generate (type, text, file name)
        var samples = new List<(BaseEncodeType encodeType, string codeText, string fileName)>
        {
            (EncodeTypes.Code128, "ABC123456", "code128.png"),
            (EncodeTypes.Code39, "CODE39", "code39.png"),
            (EncodeTypes.QR, "https://example.com", "qr.png")
        };

        // --------------------------------------------------------------------
        // Generate barcode images and save them as PNG files in the temp folder
        // --------------------------------------------------------------------
        foreach (var sample in samples)
        {
            string filePath = Path.Combine(tempFolder, sample.fileName);
            using (var generator = new BarcodeGenerator(sample.encodeType, sample.codeText))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
        }

        // Prepare CSV header line
        var csvLines = new List<string>();
        csvLines.Add("FileName,CodeTypeName,CodeText,Confidence,ReadingQuality");

        // ---------------------------------------------------------------
        // Read each generated barcode using maximum quality settings
        // and low barcode quality mode, then collect result data
        // ---------------------------------------------------------------
        foreach (var sample in samples)
        {
            string filePath = Path.Combine(tempFolder, sample.fileName);
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                continue;
            }

            using (var reader = new BarCodeReader(filePath, DecodeType.AllSupportedTypes))
            {
                // Apply the highest quality settings and lower the barcode quality mode
                reader.QualitySettings = QualitySettings.MaxQuality;
                reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low;

                // Read all barcodes from the image
                BarCodeResult[] results = reader.ReadBarCodes();
                foreach (BarCodeResult result in results)
                {
                    // Build a CSV line with the relevant information
                    string line = $"{sample.fileName},{result.CodeTypeName},{result.CodeText},{result.Confidence},{result.ReadingQuality}";
                    csvLines.Add(line);
                }
            }
        }

        // Write the collected data to a CSV file in the temporary folder
        string csvPath = Path.Combine(tempFolder, "summary.csv");
        File.WriteAllLines(csvPath, csvLines);
        Console.WriteLine($"CSV summary written to: {csvPath}");
    }
}