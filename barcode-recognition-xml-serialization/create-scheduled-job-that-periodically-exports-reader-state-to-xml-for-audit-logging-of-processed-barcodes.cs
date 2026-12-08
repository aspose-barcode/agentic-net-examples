// Title: Scheduled barcode audit logging with XML export
// Description: Demonstrates generating sample barcodes, reading them, and exporting the reader state to XML for audit purposes.
// Category-Description: This example belongs to the Aspose.BarCode reading and reporting category. It shows how to use BarcodeGenerator to create barcodes, BarCodeReader to decode them, and the ExportToXml method to capture the reader's internal state. Typical use cases include periodic audit logging, compliance reporting, and troubleshooting of barcode processing pipelines. Developers often need to schedule such jobs to maintain traceability of processed barcodes.
/// Prompt: Create a scheduled job that periodically exports reader state to XML for audit logging of processed barcodes.
/// Tags: barcode generation, barcode reading, xml export, audit logging, scheduled job, code128, qr, pdf417

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates sample barcodes, reads them, and exports the reader state to XML for audit logging.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Executes the barcode generation, reading, and audit export workflow.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for generated barcode images
        string barcodeFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(barcodeFolder);

        // Create a temporary folder for audit XML files
        string auditFolder = Path.Combine(Path.GetTempPath(), "Audit_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(auditFolder);

        // Define a list of sample barcodes to generate (symbology, text)
        var samples = new List<(BaseEncodeType encode, string text)>
        {
            (EncodeTypes.Code128, "Sample123"),
            (EncodeTypes.QR, "https://example.com"),
            (EncodeTypes.Pdf417, "PDF417Data")
        };

        var barcodeFiles = new List<string>();

        // Generate barcode images and store their file paths
        foreach (var (encode, text) in samples)
        {
            string filePath = Path.Combine(barcodeFolder, $"{encode}_{Guid.NewGuid().ToString("N")}.png");
            using (var generator = new BarcodeGenerator(encode, text))
            {
                // Set image resolution (X dimension) for better readability
                generator.Parameters.Barcode.XDimension.Pixels = 2;
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            barcodeFiles.Add(filePath);
        }

        // Process each generated barcode image: read it and export the reader state to XML
        foreach (string imagePath in barcodeFiles)
        {
            if (!File.Exists(imagePath))
            {
                Console.WriteLine($"File not found: {imagePath}");
                continue;
            }

            try
            {
                using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
                {
                    // Configure reader settings
                    reader.BarcodeSettings.StripFNC = true;
                    reader.QualitySettings.XDimension = XDimensionMode.Small;

                    // Perform barcode reading
                    BarCodeResult[] results = reader.ReadBarCodes();

                    Console.WriteLine($"Processed: {Path.GetFileName(imagePath)} - Barcodes found: {results.Length}");
                    foreach (BarCodeResult result in results)
                    {
                        Console.WriteLine($"  Type: {result.CodeTypeName}, Text: {result.CodeText}");
                    }

                    // Export the internal reader state to an XML file for audit purposes
                    string xmlPath = Path.Combine(auditFolder, Path.GetFileNameWithoutExtension(imagePath) + "_state.xml");
                    reader.ExportToXml(xmlPath);
                    Console.WriteLine($"  Reader state exported to: {xmlPath}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing {imagePath}: {ex.Message}");
            }
        }

        Console.WriteLine("Audit logging completed.");
    }
}