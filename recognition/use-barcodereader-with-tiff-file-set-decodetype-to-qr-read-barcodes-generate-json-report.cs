// Title: Read QR Code from TIFF and Generate JSON Report
// Description: Demonstrates using Aspose.BarCode's BarCodeReader to decode QR codes embedded in a TIFF image and produce a JSON report of the detected symbols.
// Category-Description: This example belongs to the barcode recognition category of Aspose.BarCode. It showcases the BarCodeReader class with a specific DecodeType (QR) to extract barcode data from image files, a common requirement for document processing, inventory management, and mobile scanning solutions. Developers often need to read barcodes from various image formats, filter by symbology, and export results for downstream systems; this snippet illustrates those steps and how to serialize the findings to JSON.
// Prompt: Use BarCodeReader with TIFF file, set DecodeType to QR, read barcodes, generate JSON report.
// Tags: qr, barcode, tiff, json, report, aspose.barcode, barcodereader, decode, generation

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that reads QR codes from a TIFF image using Aspose.BarCode
/// and writes a detailed JSON report containing barcode type, text, position,
/// size, and rotation angle.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Setup temporary working directory and file paths
        // --------------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string tiffPath = Path.Combine(tempDir, "sample_qr.tif");
        string jsonReportPath = Path.Combine(tempDir, "report.json");

        // --------------------------------------------------------------------
        // Ensure a sample TIFF file exists – generate a QR barcode if missing
        // --------------------------------------------------------------------
        if (!File.Exists(tiffPath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello Aspose"))
            {
                generator.Save(tiffPath, BarCodeImageFormat.Tiff);
            }
        }

        // --------------------------------------------------------------------
        // Prepare a collection to hold report items for each detected barcode
        // --------------------------------------------------------------------
        var reportItems = new List<ReportItem>();

        // --------------------------------------------------------------------
        // Read QR barcodes from the TIFF file using BarCodeReader with DecodeType.QR
        // --------------------------------------------------------------------
        if (File.Exists(tiffPath))
        {
            using (var reader = new BarCodeReader(tiffPath, DecodeType.QR))
            {
                foreach (var result in reader.ReadBarCodes())
                {
                    var bounds = result.Region.Rectangle;
                    var item = new ReportItem
                    {
                        CodeType = result.CodeTypeName,
                        CodeText = result.CodeText,
                        X = bounds.X,
                        Y = bounds.Y,
                        Width = bounds.Width,
                        Height = bounds.Height,
                        Angle = result.Region.Angle
                    };
                    reportItems.Add(item);
                }
            }
        }
        else
        {
            Console.WriteLine($"File not found: {tiffPath}");
        }

        // --------------------------------------------------------------------
        // Serialize the collected report items to a formatted JSON string
        // --------------------------------------------------------------------
        string json = JsonSerializer.Serialize(reportItems, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(jsonReportPath, json);

        // --------------------------------------------------------------------
        // Output the locations of the generated files and display the JSON report
        // --------------------------------------------------------------------
        Console.WriteLine($"TIFF file: {tiffPath}");
        Console.WriteLine($"JSON report: {jsonReportPath}");
        Console.WriteLine("Report content:");
        Console.WriteLine(json);
    }

    /// <summary>
    /// Represents a single barcode detection result for inclusion in the JSON report.
    /// </summary>
    class ReportItem
    {
        public string CodeType { get; set; }
        public string CodeText { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public double Angle { get; set; }
    }
}