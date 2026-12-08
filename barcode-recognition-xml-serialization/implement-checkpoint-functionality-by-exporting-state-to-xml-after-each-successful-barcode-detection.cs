// Title: Barcode Generation, Detection, and Checkpoint Export to XML
// Description: Demonstrates generating several barcode images, detecting them, and exporting the reader state to XML after each successful detection.
// Category-Description: Shows Aspose.BarCode generation and recognition workflow. Uses BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and ExportToXml for checkpointing. Typical use cases include batch processing of images, audit trails, and state persistence during long-running barcode scanning operations. Developers often need to generate barcodes, read them, and store intermediate results for debugging or recovery.
// Prompt: Implement checkpoint functionality by exporting the state to XML after each successful barcode detection.
// Tags: barcode generation, barcode recognition, checkpoint, xml export, aspose.barcode, code128, qr, datamatrix

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that creates barcode images, reads them, and saves a checkpoint XML after each successful detection.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for all generated files and checkpoints
        string tempFolder = Path.Combine(Path.GetTempPath(), "Checkpoint_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define sample barcode data (type, text, output file name)
        var samples = new List<(BaseEncodeType encodeType, string codeText, string fileName)>
        {
            (EncodeTypes.Code128, "ABC123456", "code128.png"),
            (EncodeTypes.QR, "https://example.com", "qr.png"),
            (EncodeTypes.DataMatrix, "DM12345", "datamatrix.png")
        };

        // --------------------------------------------------------------------
        // Generate barcode images and save them to the temporary folder
        // --------------------------------------------------------------------
        foreach (var (encodeType, codeText, fileName) in samples)
        {
            using (var generator = new BarcodeGenerator(encodeType, codeText))
            {
                string filePath = Path.Combine(tempFolder, fileName);
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
        }

        // --------------------------------------------------------------------
        // Build a list of the generated image file paths
        // --------------------------------------------------------------------
        var barcodeFiles = new List<string>();
        foreach (var (_, _, fileName) in samples)
        {
            string filePath = Path.Combine(tempFolder, fileName);
            if (File.Exists(filePath))
                barcodeFiles.Add(filePath);
        }

        // --------------------------------------------------------------------
        // Decode each barcode image and export the reader state as an XML checkpoint
        // --------------------------------------------------------------------
        BaseDecodeType decodeAll = DecodeType.AllSupportedTypes;
        int checkpointIndex = 1;

        foreach (string imagePath in barcodeFiles)
        {
            if (!File.Exists(imagePath))
                continue;

            using (var reader = new BarCodeReader(imagePath, decodeAll))
            {
                BarCodeResult[] results = reader.ReadBarCodes();

                if (results != null && results.Length > 0)
                {
                    Console.WriteLine($"Detected {results.Length} barcode(s) in '{Path.GetFileName(imagePath)}':");
                    foreach (var result in results)
                    {
                        Console.WriteLine($"  Type: {result.CodeTypeName}, Text: {result.CodeText}");
                    }

                    // Export the current reader state to an XML file (checkpoint)
                    string checkpointPath = Path.Combine(tempFolder, $"checkpoint_{checkpointIndex}.xml");
                    reader.ExportToXml(checkpointPath);
                    Console.WriteLine($"Reader state exported to '{Path.GetFileName(checkpointPath)}'.");
                    checkpointIndex++;
                }
                else
                {
                    Console.WriteLine($"No barcode detected in '{Path.GetFileName(imagePath)}'.");
                }
            }
        }

        Console.WriteLine("Processing completed.");
    }
}