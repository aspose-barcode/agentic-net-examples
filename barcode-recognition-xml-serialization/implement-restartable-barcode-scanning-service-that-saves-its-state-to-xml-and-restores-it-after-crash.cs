// Title: Restartable Barcode Scanning Service with XML State Persistence
// Description: Demonstrates how to generate barcodes, scan them, export the scanner state to XML, and resume scanning after a simulated restart, ensuring progress is saved across crashes.
// Category-Description: This example belongs to the Aspose.BarCode scanning and state management category. It shows how to use BarCodeReader, ExportToXml, and ImportFromXml to persist reader settings and progress. Typical use cases include long‑running batch scanning services that must recover after failures. Developers often need to save and restore reader state, track processed files, and continue processing without re‑reading already scanned images.
// Prompt: Implement a restartable barcode scanning service that saves its state to XML and restores it after a crash.
// Tags: barcode, scanning, restartable, xml, state, exporttoxml, importfromxml, code128, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates a restartable barcode scanning service that persists its state to XML.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample barcodes, scans them while saving progress,
    /// and simulates a service restart by importing the saved reader state.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for generated barcode images and state files
        string workFolder = Path.Combine(Path.GetTempPath(), "BarcodeService_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // Define file paths for progress tracking and reader state persistence
        string progressPath = Path.Combine(workFolder, "progress.txt");
        string readerStatePath = Path.Combine(workFolder, "readerState.xml");

        // Generate a few sample barcode images (Code128) for the demo
        List<string> barcodeFiles = new List<string>();
        for (int i = 0; i < 3; i++)
        {
            string filePath = Path.Combine(workFolder, $"barcode_{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, $"CODE{i + 1}"))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            barcodeFiles.Add(filePath);
        }

        // Determine the index to resume from by reading the progress file (if it exists)
        int startIndex = 0;
        if (File.Exists(progressPath))
        {
            string txt = File.ReadAllText(progressPath);
            if (int.TryParse(txt, out int idx) && idx >= 0 && idx < barcodeFiles.Count)
                startIndex = idx;
        }

        // Process each barcode image starting from the saved index
        for (int idx = startIndex; idx < barcodeFiles.Count; idx++)
        {
            string imagePath = barcodeFiles[idx];
            Console.WriteLine($"Processing file {Path.GetFileName(imagePath)} (index {idx})");

            // Create a new reader for the current image and configure it
            using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
            {
                // Example setting: ignore FNC characters during decoding
                reader.BarcodeSettings.StripFNC = true;

                // Export the pre‑read state to XML (useful for debugging or later restoration)
                reader.ExportToXml(readerStatePath);

                // Perform the actual barcode reading
                BarCodeResult[] results = reader.ReadBarCodes();
                foreach (var result in results)
                {
                    Console.WriteLine($"  Detected: {result.CodeTypeName} -> {result.CodeText}");
                }

                // Export the post‑read state to XML (captures any internal changes)
                reader.ExportToXml(readerStatePath);
            }

            // Simulate a service restart by importing the previously saved state
            using (var importedReader = BarCodeReader.ImportFromXml(readerStatePath))
            {
                // Re‑associate the imported reader with the same image and decode type
                importedReader.SetBarCodeImage(imagePath);
                importedReader.SetBarCodeReadType(DecodeType.Code128);

                // Read barcodes again to demonstrate that the imported state works
                BarCodeResult[] importedResults = importedReader.ReadBarCodes();
                foreach (var res in importedResults)
                {
                    Console.WriteLine($"  (After restart) {res.CodeTypeName} -> {res.CodeText}");
                }
            }

            // Record progress so that a crash after this point can resume from the next file
            File.WriteAllText(progressPath, (idx + 1).ToString());
        }

        Console.WriteLine("Processing completed.");
    }
}