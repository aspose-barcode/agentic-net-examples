// Title: Batch barcode extraction and XML export
// Description: Demonstrates how to generate multiple barcode images, read them in a batch, and export each recognition result to a separate XML file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to create barcodes, BarCodeReader to decode them, and ExportToXml to persist the recognition state. Typical scenarios include bulk processing of scanned documents, automated inventory checks, and archival of barcode data. Developers working with batch barcode workflows often need to generate test images, read multiple files efficiently, and store results in a machine‑readable format such as XML.
// Prompt: Create a batch process that reads multiple images, extracts barcodes, and writes each state to separate XML files.
// Tags: barcode symbology, batch processing, xml export, generation, recognition, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates batch generation of barcode images, their recognition, and exporting each recognition state to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates sample barcodes, reads them, and writes recognition results to XML files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the batch process
        string batchFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(batchFolder);

        // ------------------------------------------------------------
        // Generate sample barcode images (Code128) and collect file paths
        // ------------------------------------------------------------
        List<string> barcodeFiles = new List<string>();
        for (int i = 0; i < 5; i++)
        {
            string codeText = $"CODE{i:D3}";
            string imagePath = Path.Combine(batchFolder, $"barcode_{i}.png");

            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
                generator.Parameters.BackColor = Aspose.Drawing.Color.White;
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }

            barcodeFiles.Add(imagePath);
        }

        // ------------------------------------------------------------
        // Process each generated image: read barcodes and export state to XML
        // ------------------------------------------------------------
        foreach (string filePath in barcodeFiles)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                continue;
            }

            try
            {
                using (BarCodeReader reader = new BarCodeReader(filePath, DecodeType.AllSupportedTypes))
                {
                    // Perform reading to populate internal state
                    BarCodeResult[] results = reader.ReadBarCodes();

                    // Export the reader state to an XML file (same name with .xml extension)
                    string xmlPath = Path.ChangeExtension(filePath, ".xml");
                    reader.ExportToXml(xmlPath);

                    Console.WriteLine($"Processed '{Path.GetFileName(filePath)}' - Detected {results.Length} barcode(s). XML saved to '{Path.GetFileName(xmlPath)}'.");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error processing file '{filePath}': {ex.Message}");
            }
        }

        // Note: The temporary folder and its contents are left on disk for inspection.
    }
}