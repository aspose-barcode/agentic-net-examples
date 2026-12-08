// Title: Merge Barcode XML State Files and Summarize Detections
// Description: Demonstrates generating barcodes, exporting their recognition state to XML, and merging those XML files into a single text summary of all detected barcodes.
// Category-Description: This example belongs to the Aspose.BarCode processing category, showcasing how to use BarcodeGenerator, BarCodeReader, and the XML state export/import APIs. Typical use cases include batch barcode processing, state persistence, and reporting of detection results across multiple images. Developers often need to generate barcodes, read them, store recognition state, and later consolidate results for auditing or analytics.
// Prompt: Implement a feature that merges multiple XML state files into a single document summarizing all detected barcodes.
// Tags: barcode generation, barcode recognition, xml export, xml import, state merge, summary report, aspose.barcode, qrcode, code128, datamatrix

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates barcode generation, recognition state export, XML import, and merging of multiple state files into a summary report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the demo. Generates sample barcodes, exports their recognition state to XML,
    /// imports the state back, and writes a consolidated summary of detected barcodes.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary working directory for generated images and XML files.
        string workDir = Path.Combine(Path.GetTempPath(), "BarcodeMergeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define sample barcodes to generate (type, text, expected decode type).
        var samples = new List<(BaseEncodeType encodeType, string codeText, BaseDecodeType decodeType)>
        {
            (EncodeTypes.QR, "Hello QR", DecodeType.QR),
            (EncodeTypes.Code128, "ABC123456", DecodeType.Code128),
            (EncodeTypes.DataMatrix, "DataMatrixSample", DecodeType.DataMatrix)
        };

        var imagePaths = new List<string>();
        var xmlPaths = new List<string>();
        var allResults = new List<(string imagePath, BarCodeResult[] results)>();

        // Generate barcodes, read them, and export recognition state to XML.
        foreach (var (encodeType, codeText, decodeType) in samples)
        {
            // Unique file names for image and XML state.
            string imageFile = Path.Combine(workDir, $"{encodeType}_{Guid.NewGuid().ToString("N")}.png");
            string xmlFile = Path.Combine(workDir, $"{encodeType}_{Guid.NewGuid().ToString("N")}.xml");

            // Generate barcode image.
            using (var generator = new BarcodeGenerator(encodeType, codeText))
            {
                generator.Save(imageFile, BarCodeImageFormat.Png);
            }

            // Read barcode and export its recognition state.
            using (var reader = new BarCodeReader(imageFile, decodeType))
            {
                BarCodeResult[] results = reader.ReadBarCodes();
                allResults.Add((imageFile, results));

                // Export the reader state to an XML file.
                reader.ExportToXml(xmlFile);
                xmlPaths.Add(xmlFile);
            }

            imagePaths.Add(imageFile);
        }

        // Merge XML state files and write a human‑readable summary.
        string summaryPath = Path.Combine(workDir, "BarcodeSummary.txt");
        using (var writer = new StreamWriter(summaryPath))
        {
            writer.WriteLine("Barcode Detection Summary");
            writer.WriteLine("==========================");
            writer.WriteLine();

            for (int i = 0; i < xmlPaths.Count; i++)
            {
                string xmlFile = xmlPaths[i];
                string imageFile = imagePaths[i];

                writer.WriteLine($"State File: {Path.GetFileName(xmlFile)}");
                writer.WriteLine($"Associated Image: {Path.GetFileName(imageFile)}");

                // Import reader state from the XML file.
                using (var importedReader = BarCodeReader.ImportFromXml(xmlFile))
                {
                    // Associate the original image with the imported state (state does not store the image).
                    importedReader.SetBarCodeImage(imageFile);

                    // Re‑read barcodes using the imported state.
                    BarCodeResult[] results = importedReader.ReadBarCodes();

                    if (results.Length == 0)
                    {
                        writer.WriteLine("  No barcodes detected.");
                    }
                    else
                    {
                        foreach (var result in results)
                        {
                            writer.WriteLine($"  Type: {result.CodeTypeName}");
                            writer.WriteLine($"  Text: {result.CodeText}");
                            writer.WriteLine($"  Quality: {result.ReadingQuality}");
                        }
                    }
                }

                writer.WriteLine();
            }
        }

        // Inform the user where the summary file was created.
        Console.WriteLine("Barcode summary generated at:");
        Console.WriteLine(summaryPath);
    }
}