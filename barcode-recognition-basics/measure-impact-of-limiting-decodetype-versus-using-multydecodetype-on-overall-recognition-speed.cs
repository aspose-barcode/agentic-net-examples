// Title: Compare DecodeType vs MultiDecodeType recognition speed
// Description: Demonstrates measuring barcode recognition time when limiting decoding to a single symbology versus using MultiDecodeType for multiple symbologies.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, showcasing how to use BarCodeReader with DecodeType and MultiDecodeType. It illustrates typical use cases such as performance benchmarking across different decoding strategies, helping developers choose optimal settings for high‑throughput scanning scenarios.
// Prompt: Measure the impact of limiting DecodeType versus using MultyDecodeType on overall recognition speed.
// Tags: barcode, recognition, speed, decodetype, multidecodetype, code128, qr, datamatrix, pdf417, aspose.barcode

using System;
using System.Diagnostics;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Sample program that generates Code128 barcodes, then compares the
/// recognition performance of a single DecodeType against a MultiDecodeType
/// covering several symbologies.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates temporary barcode images, measures recognition
    /// times using different decoding configurations, outputs the results,
    /// and cleans up the temporary files.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for sample barcodes
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSpeedTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate sample Code128 barcodes and store their file paths
        string[] barcodeFiles = new string[5];
        for (int i = 0; i < barcodeFiles.Length; i++)
        {
            string filePath = Path.Combine(tempFolder, $"code128_{i}.png");
            string codeText = $"Test{i}";
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            barcodeFiles[i] = filePath;
        }

        // ------------------------------------------------------------
        // Measure recognition time when decoding only Code128 (limited DecodeType)
        // ------------------------------------------------------------
        var limitedStopwatch = Stopwatch.StartNew();
        int limitedCount = 0;
        foreach (string file in barcodeFiles)
        {
            using (var reader = new BarCodeReader(file, DecodeType.Code128))
            {
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    limitedCount++;
                }
            }
        }
        limitedStopwatch.Stop();

        // ------------------------------------------------------------
        // Measure recognition time when decoding multiple symbologies (MultiDecodeType)
        // ------------------------------------------------------------
        BaseDecodeType[] multiTypes = new BaseDecodeType[]
        {
            DecodeType.Code128,
            DecodeType.QR,
            DecodeType.DataMatrix,
            DecodeType.Pdf417
        };
        var multiDecode = new MultiDecodeType(multiTypes);

        var multiStopwatch = Stopwatch.StartNew();
        int multiCount = 0;
        foreach (string file in barcodeFiles)
        {
            using (var reader = new BarCodeReader(file, multiDecode))
            {
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    multiCount++;
                }
            }
        }
        multiStopwatch.Stop();

        // Output the timing and count results to the console
        Console.WriteLine($"Limited DecodeType (Code128) - Time: {limitedStopwatch.ElapsedMilliseconds} ms, Barcodes read: {limitedCount}");
        Console.WriteLine($"MultiDecodeType (multiple types) - Time: {multiStopwatch.ElapsedMilliseconds} ms, Barcodes read: {multiCount}");

        // Clean up temporary barcode image files and the folder
        foreach (string file in barcodeFiles)
        {
            if (File.Exists(file))
            {
                File.Delete(file);
            }
        }
        if (Directory.Exists(tempFolder))
        {
            Directory.Delete(tempFolder, true);
        }
    }
}