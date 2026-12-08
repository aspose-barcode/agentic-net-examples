// Title: Batch generate ITF-14 barcodes with custom frame thickness and zip them
// Description: Demonstrates generating ITF-14 barcodes for a list of inventory items, each with its own frame thickness, and packaging the images into a ZIP archive.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use BarcodeGenerator with EncodeTypes.ITF14, configure barcode parameters such as X‑dimension and frame border, save images in PNG format, and archive multiple files using System.IO.Compression. Developers working with inventory labeling, batch barcode creation, or automated document workflows commonly need these patterns.
// Prompt: Batch generate ITF barcodes for inventory list, applying individual frame thickness, save ZIP archive.
// Tags: itf14, barcode, generation, zip, aspose.barcode, image, batch

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates ITF‑14 barcodes for a set of inventory codes, applies a custom frame thickness to each,
/// saves the images to a temporary folder, and creates a ZIP archive containing all generated files.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the barcode generation, archiving, and cleanup steps.
    /// </summary>
    static void Main()
    {
        // Define sample inventory items: each tuple contains the 14‑digit code and its desired frame thickness (pixels)
        var inventory = new List<(string Code, float FrameThickness)>
        {
            ("12345678901231", 5f),
            ("23456789012345", 8f),
            ("34567890123456", 12f),
            ("45678901234567", 3f),
            ("56789012345678", 10f)
        };

        // Create a unique temporary folder for the generated barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "ITFBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        var generatedFiles = new List<string>();

        // Generate a barcode image for each inventory item
        foreach (var item in inventory)
        {
            string filePath = Path.Combine(tempFolder, $"ITF_{item.Code}.png");

            // Initialize the generator with ITF‑14 symbology and the item code
            using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, item.Code))
            {
                // Set the X‑dimension (module width) in pixels
                generator.Parameters.Barcode.XDimension.Pixels = 2f;

                // Configure the frame border and apply the item‑specific thickness
                generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.Frame;
                generator.Parameters.Barcode.ITF.BorderThickness.Pixels = item.FrameThickness;

                // Save the barcode as a PNG image
                generator.Save(filePath, BarCodeImageFormat.Png);
            }

            generatedFiles.Add(filePath);
            Console.WriteLine($"Generated barcode for {item.Code} at {filePath}");
        }

        // Create a ZIP archive that contains all generated barcode images
        string zipPath = Path.Combine(Directory.GetCurrentDirectory(), "ITFBarcodes.zip");
        using (var zipStream = new FileStream(zipPath, FileMode.Create))
        using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create, true))
        {
            foreach (var file in generatedFiles)
            {
                try
                {
                    // Add each image file to the archive with optimal compression
                    var entry = archive.CreateEntry(Path.GetFileName(file), CompressionLevel.Optimal);
                    using (var entryStream = entry.Open())
                    using (var fileStream = new FileStream(file, FileMode.Open, FileAccess.Read))
                    {
                        fileStream.CopyTo(entryStream);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to add {file} to ZIP: {ex.Message}");
                }
            }
        }

        Console.WriteLine($"All barcodes zipped to {zipPath}");

        // Clean up the temporary folder and its contents
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to delete temporary folder: {ex.Message}");
        }
    }
}