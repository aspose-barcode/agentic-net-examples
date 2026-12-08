// Title: Compare detection rates of small Code128 barcodes using XDimension mode
// Description: Generates small Code128 barcodes by reducing XDimension and compares detection success using default settings versus XDimension Small mode.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition APIs. Shows how to create barcodes with custom XDimension, read them with BarCodeReader, and adjust QualitySettings.XDimension to improve detection of tiny symbols. Useful for developers needing to scan small barcodes in constrained spaces, covering key classes like BarcodeGenerator, BarCodeReader, XDimensionMode, and typical use cases such as quality tuning and batch processing.
// Prompt: Compare detection rates of small barcodes using XDimension mode versus default detection.
// Tags: barcode, code128, detection, xdimension, generation, recognition, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates how XDimension mode affects detection of small barcodes.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates small Code128 barcodes, reads them with default settings and with XDimension Small mode,
    /// then outputs detection statistics.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for generated barcodes
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeXDimTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Store paths of generated barcode images
        List<string> barcodeFiles = new List<string>();

        // Generate sample small Code128 barcodes
        for (int i = 0; i < 5; i++)
        {
            string codeText = "Test" + i;
            string filePath = Path.Combine(tempFolder, $"barcode_{i}.png");

            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Reduce XDimension to make the barcode visually small
                generator.Parameters.Barcode.XDimension.Point = 1f;
                generator.Save(filePath, BarCodeImageFormat.Png);
            }

            barcodeFiles.Add(filePath);
        }

        // Detect barcodes using default reader settings
        int defaultDetected = 0;
        foreach (string file in barcodeFiles)
        {
            using (var reader = new BarCodeReader(file, DecodeType.Code128))
            {
                BarCodeResult[] results = reader.ReadBarCodes();
                if (results.Length > 0)
                {
                    defaultDetected++;
                }
            }
        }

        // Detect barcodes using XDimension Small mode (enhanced for tiny symbols)
        int xDimensionDetected = 0;
        foreach (string file in barcodeFiles)
        {
            using (var reader = new BarCodeReader(file, DecodeType.Code128))
            {
                // Enable Small XDimension detection mode
                reader.QualitySettings.XDimension = XDimensionMode.Small;
                BarCodeResult[] results = reader.ReadBarCodes();
                if (results.Length > 0)
                {
                    xDimensionDetected++;
                }
            }
        }

        // Output detection results
        Console.WriteLine($"Total barcodes generated: {barcodeFiles.Count}");
        Console.WriteLine($"Detected with default settings: {defaultDetected}");
        Console.WriteLine($"Detected with XDimension Small mode: {xDimensionDetected}");

        // Clean up temporary files and folder
        try
        {
            foreach (string file in barcodeFiles)
            {
                File.Delete(file);
            }
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}