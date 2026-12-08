// Title: Read barcodes from PNG, sort by custom priority, and generate a text report
// Description: Demonstrates how to read all supported barcodes from a PNG image using Aspose.BarCode, reorder them according to an external priority list, and write the ordered results to a CSV‑style text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It showcases the BarCodeReader class for extracting BarCodeResult objects, typical for inventory, logistics, or document processing scenarios where multiple symbologies need to be read, prioritized, and reported. Developers often need to batch‑process images, apply business‑specific ordering, and export results for downstream systems.
// Prompt: Read barcodes from a PNG, apply custom ordering based on external priority list, and write the ordered report to a file.
// Tags: barcode, read, sort, report, text file, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads barcodes from a PNG image, orders them using a custom priority list,
/// and writes the ordered data to a text report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts optional command‑line arguments for the input image path and output report path.
    /// </summary>
    /// <param name="args">[0] – path to PNG image (default: "sample.png"); [1] – path to report file (default: "barcode_report.txt").</param>
    static void Main(string[] args)
    {
        // Resolve input and output file paths from command‑line arguments or use defaults.
        string imagePath = args.Length > 0 ? args[0] : "sample.png";
        string reportPath = args.Length > 1 ? args[1] : "barcode_report.txt";

        // Verify that the source image exists before attempting to read.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // --------------------------------------------------------------------
        // Define an external priority list that determines the custom ordering.
        // --------------------------------------------------------------------
        List<string> priorityList = new List<string>
        {
            "ABC123",
            "XYZ789",
            "123456"
        };

        // --------------------------------------------------------------
        // Read all supported barcodes from the PNG image using BarCodeReader.
        // --------------------------------------------------------------
        BaseDecodeType decodeType = DecodeType.AllSupportedTypes;
        List<BarCodeResult> results = new List<BarCodeResult>();

        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            BarCodeResult[] found = reader.ReadBarCodes();
            if (found != null && found.Length > 0)
            {
                results.AddRange(found);
            }
        }

        // --------------------------------------------------------------
        // Sort the results: first by presence in the priority list, then alphabetically.
        // --------------------------------------------------------------
        results.Sort((a, b) =>
        {
            int indexA = priorityList.IndexOf(a.CodeText);
            int indexB = priorityList.IndexOf(b.CodeText);
            bool aIn = indexA >= 0;
            bool bIn = indexB >= 0;

            if (aIn && bIn) return indexA.CompareTo(indexB);
            if (aIn) return -1;
            if (bIn) return 1;
            return string.Compare(a.CodeText, b.CodeText, StringComparison.Ordinal);
        });

        // --------------------------------------------------------------
        // Write the ordered barcode data to a CSV‑style text file.
        // --------------------------------------------------------------
        using (StreamWriter writer = new StreamWriter(reportPath, false))
        {
            writer.WriteLine("CodeText,CodeType");
            foreach (BarCodeResult result in results)
            {
                writer.WriteLine($"{result.CodeText},{result.CodeTypeName}");
            }
        }

        Console.WriteLine($"Report written to {reportPath}");
    }
}