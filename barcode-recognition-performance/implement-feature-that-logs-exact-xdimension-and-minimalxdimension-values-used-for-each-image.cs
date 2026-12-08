// Title: Log XDimension and MinimalXDimension for Generated Barcodes
// Description: Demonstrates generating Code128 barcodes with a specific XDimension and then recognizing them using MinimalXDimension, logging both values for each image.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, showcasing how to control barcode size via XDimension during creation and how to configure MinimalXDimension during reading. It uses BarcodeGenerator, BarCodeReader, and related quality settings—common tasks for developers needing precise barcode dimensions for printing or scanning applications.
// Prompt: Implement a feature that logs the exact XDimension and MinimalXDimension values used for each image.
// Tags: barcode symbology, generation, recognition, xdimension, minimalxdimension, aspose.barcode, png

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates barcode generation with XDimension logging and subsequent recognition with MinimalXDimension logging.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates barcodes, logs XDimension, reads them back logging MinimalXDimension, and cleans up.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for generated images
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Sample data for barcodes: text and corresponding encode type
        var barcodeData = new List<(string Text, BaseEncodeType Encode)>
        {
            ("ABC123", EncodeTypes.Code128),
            ("XYZ789", EncodeTypes.Code128),
            ("HELLO", EncodeTypes.Code128)
        };

        // Store generated file paths together with the XDimension used during generation
        var generatedInfo = new List<(string Path, float XDimensionPoint)>();

        // -----------------------------------------------------------------
        // Generate barcodes with a fixed XDimension and log the value used
        // -----------------------------------------------------------------
        foreach (var (text, encode) in barcodeData)
        {
            string filePath = Path.Combine(tempFolder, $"{text}.png");
            using (var generator = new BarcodeGenerator(encode, text))
            {
                // Set XDimension to a specific value (points)
                generator.Parameters.Barcode.XDimension.Point = 2f;

                // Save the barcode image as PNG
                generator.Save(filePath, BarCodeImageFormat.Png);

                // Log the XDimension used for generation
                Console.WriteLine($"Generated '{filePath}' with XDimension = {generator.Parameters.Barcode.XDimension.Point} pt");

                // Keep track of the file path and XDimension for later verification
                generatedInfo.Add((filePath, generator.Parameters.Barcode.XDimension.Point));
            }
        }

        // ---------------------------------------------------------------
        // Read each barcode, configure MinimalXDimension, and log both values
        // ---------------------------------------------------------------
        foreach (var (path, xDim) in generatedInfo)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine($"File not found: {path}");
                continue;
            }

            // Use Code128 decode type for all samples
            BaseDecodeType decodeType = DecodeType.Code128;

            using (var reader = new BarCodeReader(path, decodeType))
            {
                // Configure recognition to use MinimalXDimension mode
                reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
                reader.QualitySettings.MinimalXDimension = 1f; // pixels

                // Perform recognition
                BarCodeResult[] results = reader.ReadBarCodes();

                // Log the XDimension (generation) and MinimalXDimension (recognition) values
                Console.WriteLine($"Reading '{path}':");
                Console.WriteLine($"  XDimension (generation) = {xDim} pt");
                Console.WriteLine($"  MinimalXDimension (recognition) = {reader.QualitySettings.MinimalXDimension} px");
                Console.WriteLine($"  Detected {results.Length} barcode(s).");

                // Output details of each detected barcode
                foreach (var result in results)
                {
                    Console.WriteLine($"    Type: {result.CodeTypeName}, Text: {result.CodeText}");
                }
            }
        }

        // -------------------------------------------------
        // Clean up temporary files and folder
        // -------------------------------------------------
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // If deletion fails, ignore – OS will clean up later
        }
    }
}