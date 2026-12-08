// Title: Batch barcode image processing with CSV timing report
// Description: Demonstrates generating barcode images of various formats, recognizing them, and creating a CSV file that records the time taken for each recognition.
// Category-Description: This example belongs to the Aspose.BarCode batch processing category, showcasing how to use BarcodeGenerator, BarCodeReader, and related classes to handle multiple image formats, measure performance, and produce structured reports. Typical use cases include bulk barcode validation, performance benchmarking, and automated reporting in inventory or logistics systems. Developers often need to generate sample barcodes, read them from files, and export results for analysis.
// Prompt: Batch process a directory of mixed‑format images and generate a CSV report of recognition times.
// Tags: barcode, symbology, batch processing, csv, recognition, performance, aspose.barcode, generation, reading

using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates batch generation of barcode images, recognition of each image,
/// and creation of a CSV report containing recognition times.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates sample barcodes, reads them,
    /// measures recognition duration, and writes a CSV summary.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // 1. Create a unique temporary folder for generated images and report.
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // ---------------------------------------------------------------
        // 2. Define sample barcodes to generate (different symbologies/formats).
        // ---------------------------------------------------------------
        var samples = new List<(BaseEncodeType Encode, string CodeText, BarCodeImageFormat Format, string Extension)>
        {
            (EncodeTypes.Code128, "Sample123", BarCodeImageFormat.Png, ".png"),
            (EncodeTypes.QR, "Sample123", BarCodeImageFormat.Jpeg, ".jpg"),
            (EncodeTypes.DataMatrix, "Sample123", BarCodeImageFormat.Bmp, ".bmp"),
            (EncodeTypes.Aztec, "Sample123", BarCodeImageFormat.Gif, ".gif")
        };

        var generatedFiles = new List<string>();

        // -------------------------------------------------
        // 3. Generate barcode images and store their paths.
        // -------------------------------------------------
        foreach (var (encode, codeText, format, ext) in samples)
        {
            string filePath = Path.Combine(
                tempFolder,
                $"barcode_{encode.GetType().Name}_{Guid.NewGuid().ToString("N")}{ext}");

            using (var generator = new BarcodeGenerator(encode, codeText))
            {
                generator.Save(filePath, format);
            }

            generatedFiles.Add(filePath);
        }

        // -------------------------------------------------
        // 4. Prepare CSV header line for the report file.
        // -------------------------------------------------
        string csvPath = Path.Combine(tempFolder, "report.csv");
        var csvLines = new List<string> { "FileName,Symbology,RecognitionTimeMs" };

        // -------------------------------------------------
        // 5. Process each generated image, measure recognition time.
        // -------------------------------------------------
        foreach (string file in generatedFiles)
        {
            if (!File.Exists(file))
            {
                Console.WriteLine($"File not found: {file}");
                continue;
            }

            Stopwatch sw = new Stopwatch();

            try
            {
                using (var reader = new BarCodeReader(file, DecodeType.AllSupportedTypes))
                {
                    sw.Start();
                    BarCodeResult[] results = reader.ReadBarCodes();
                    sw.Stop();

                    string symbology = results.Length > 0 ? results[0].CodeTypeName : "None";
                    csvLines.Add($"{Path.GetFileName(file)},{symbology},{sw.ElapsedMilliseconds}");
                }
            }
            catch (ArgumentException ex)
            {
                // Image loading failed or format unsupported – log and record error.
                Console.WriteLine($"Skipping file due to error: {file}. Message: {ex.Message}");
                csvLines.Add($"{Path.GetFileName(file)},Error,{sw.ElapsedMilliseconds}");
            }
        }

        // -------------------------------------------------
        // 6. Write the accumulated CSV lines to the report file.
        // -------------------------------------------------
        File.WriteAllLines(csvPath, csvLines);
        Console.WriteLine($"CSV report generated at: {csvPath}");
    }
}