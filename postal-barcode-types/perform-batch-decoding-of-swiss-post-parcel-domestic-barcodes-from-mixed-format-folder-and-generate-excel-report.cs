// Title: Batch decode Swiss Post Parcel barcodes and generate Excel report
// Description: Demonstrates how to generate Swiss Post Parcel barcode images, decode them in a batch from a mixed‑format folder, and export the results to an Excel file.
// Category-Description: Shows batch processing of barcodes using Aspose.BarCode and Aspose.Cells. The example covers barcode generation, image‑based decoding with BarCodeReader, handling non‑image files, and creating a spreadsheet report. Developers working with bulk barcode operations, quality analysis, or integration with Office documents will find the pattern useful.
// Prompt: Perform batch decoding of Swiss Post Parcel domestic barcodes from a mixed‑format folder and generate an Excel report.
// Tags: swisspostparcel, batch decoding, excel, aspose.barcode, aspose.cells, barcode generation, barcode recognition

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Cells;

/// <summary>
/// Example program that creates Swiss Post Parcel barcode images, decodes them in a batch,
/// and writes the decoding results to an Excel report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates barcodes, performs batch decoding,
    /// and produces an Excel file with the results.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Create a unique temporary folder for the batch operation
        // --------------------------------------------------------------------
        string batchFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(batchFolder);

        // --------------------------------------------------------------------
        // List to keep track of generated barcode image file paths
        // --------------------------------------------------------------------
        List<string> barcodeFiles = new List<string>();

        // --------------------------------------------------------------------
        // Sample Swiss Post Parcel Domestic codes (original and 18‑digit forms)
        // --------------------------------------------------------------------
        string[] domesticCodes = new string[]
        {
            "98.34.123456.12345678",
            "99.12.654321.87654321",
            "983412345612345678",
            "993212345612345678"
        };

        // --------------------------------------------------------------------
        // Generate barcode images and store their file paths
        // --------------------------------------------------------------------
        for (int i = 0; i < domesticCodes.Length; i++)
        {
            string code = domesticCodes[i];
            string filePath = Path.Combine(batchFolder, $"SwissPost_{i + 1}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, code))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 2;
                generator.Parameters.Barcode.BarHeight.Pixels = 40;
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            barcodeFiles.Add(filePath);
        }

        // --------------------------------------------------------------------
        // Add a non‑image file to simulate a mixed‑format folder
        // --------------------------------------------------------------------
        string txtPath = Path.Combine(batchFolder, "readme.txt");
        File.WriteAllText(txtPath, "Sample text file – should be ignored by the decoder.");

        // --------------------------------------------------------------------
        // Prepare a list to hold decoding results for each processed file
        // --------------------------------------------------------------------
        var records = new List<DecodeRecord>();

        // --------------------------------------------------------------------
        // Decode each generated barcode image using BarCodeReader
        // --------------------------------------------------------------------
        foreach (string file in barcodeFiles)
        {
            try
            {
                BaseDecodeType decodeType = DecodeType.SwissPostParcel;
                using (var reader = new BarCodeReader(file, decodeType))
                {
                    BarCodeResult[] results = reader.ReadBarCodes();
                    if (results.Length > 0)
                    {
                        BarCodeResult result = results[0];
                        records.Add(new DecodeRecord
                        {
                            FileName = Path.GetFileName(file),
                            CodeType = result.CodeTypeName,
                            CodeText = result.CodeText,
                            ReadingQuality = result.ReadingQuality
                        });
                    }
                    else
                    {
                        records.Add(new DecodeRecord
                        {
                            FileName = Path.GetFileName(file),
                            CodeType = "No result",
                            CodeText = string.Empty,
                            ReadingQuality = 0
                        });
                    }
                }
            }
            catch (ArgumentException ex)
            {
                // Image loading failed – skip this file and log a warning
                Console.WriteLine($"Warning: Could not load image '{Path.GetFileName(file)}' – {ex.Message}");
                records.Add(new DecodeRecord
                {
                    FileName = Path.GetFileName(file),
                    CodeType = "Load error",
                    CodeText = string.Empty,
                    ReadingQuality = 0
                });
            }
        }

        // --------------------------------------------------------------------
        // Create an Excel report using Aspose.Cells
        // --------------------------------------------------------------------
        string reportPath = Path.Combine(batchFolder, "SwissPostBatchReport.xlsx");
        using (var workbook = new Workbook())
        {
            var ws = workbook.Worksheets[0];

            // Header row
            ws.Cells[0, 0].PutValue("File Name");
            ws.Cells[0, 1].PutValue("Barcode Type");
            ws.Cells[0, 2].PutValue("Barcode Data");
            ws.Cells[0, 3].PutValue("Reading Quality");

            // Data rows
            for (int i = 0; i < records.Count; i++)
            {
                var rec = records[i];
                int row = i + 1;
                ws.Cells[row, 0].PutValue(rec.FileName);
                ws.Cells[row, 1].PutValue(rec.CodeType);
                ws.Cells[row, 2].PutValue(rec.CodeText);
                ws.Cells[row, 3].PutValue(rec.ReadingQuality);
            }

            workbook.Save(reportPath, SaveFormat.Xlsx);
        }

        Console.WriteLine($"Batch decoding completed. Report saved to: {reportPath}");
    }

    /// <summary>
    /// Simple DTO that holds the decoding result for a single barcode image.
    /// </summary>
    class DecodeRecord
    {
        public string FileName { get; set; }
        public string CodeType { get; set; }
        public string CodeText { get; set; }
        public double ReadingQuality { get; set; }
    }
}