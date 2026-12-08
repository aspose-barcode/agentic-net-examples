// Title: Detect and decode common 2D barcodes using BarCodeReader with Types2D preset
// Description: This example generates QR, DataMatrix, and Aztec barcodes, saves them as PNG images, and then reads them back using the predefined Types2D decode set to automatically detect these 2‑dimensional symbologies.
// Category-Description: Demonstrates Aspose.BarCode 2D barcode generation and recognition. It showcases the BarcodeGenerator for creating images and BarCodeReader with DecodeType.Types2D for bulk detection of common 2D symbologies. Developers working with scanning applications, inventory systems, or mobile capture can use these APIs to quickly generate test barcodes and validate recognition pipelines.
// Prompt: Apply the predefined Types2D set to BarCodeReader to automatically detect common two‑dimensional barcodes.
// Tags: qr, datamatrix, aztec, barcode detection, png, barcodegenerator, barcodereader, decodetype

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating and reading 2D barcodes (QR, DataMatrix, Aztec) using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample barcodes, reads them with the Types2D preset, and cleans up temporary files.
/// </summary>
    static void Main()
    {
        // Create a unique temporary folder for sample barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Prepare a list to hold generated image file paths
        List<string> barcodeFiles = new List<string>();

        // Define sample 2D barcode types and corresponding texts
        var samples = new (BaseEncodeType EncodeType, string Text)[]
        {
            (EncodeTypes.QR, "Sample QR Code"),
            (EncodeTypes.DataMatrix, "Sample DataMatrix"),
            (EncodeTypes.Aztec, "Sample Aztec Code")
        };

        // Generate barcode images and store their file paths
        foreach (var sample in samples)
        {
            string filePath = Path.Combine(tempFolder, $"{sample.EncodeType}.png");
            using (BarcodeGenerator generator = new BarcodeGenerator(sample.EncodeType, sample.Text))
            {
                // Set pixel size for better readability
                generator.Parameters.Barcode.XDimension.Pixels = 4f;
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            barcodeFiles.Add(filePath);
        }

        // Read the generated barcodes using the predefined Types2D set
        foreach (string file in barcodeFiles)
        {
            if (!File.Exists(file))
            {
                Console.WriteLine($"File not found: {file}");
                continue;
            }

            try
            {
                using (BarCodeReader reader = new BarCodeReader(file, DecodeType.Types2D))
                {
                    Console.WriteLine($"Reading file: {Path.GetFileName(file)}");
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        Console.WriteLine($"Detected Type: {result.CodeTypeName}");
                        Console.WriteLine($"Decoded Text: {result.CodeText}");
                    }
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Failed to load image '{file}': {ex.Message}");
            }
        }

        // Clean up temporary files and folder
        try
        {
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
        catch (Exception ex)
        {
            Console.WriteLine($"Cleanup error: {ex.Message}");
        }
    }
}