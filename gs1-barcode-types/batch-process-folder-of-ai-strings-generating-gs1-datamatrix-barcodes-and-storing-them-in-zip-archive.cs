// Title: Batch generate GS1 DataMatrix barcodes and package them into a ZIP archive
// Description: Demonstrates generating multiple GS1 DataMatrix barcodes from AI strings, saving each as a PNG image, and compressing the results into a single ZIP file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator with EncodeTypes.GS1DataMatrix. It illustrates typical batch‑processing scenarios where developers need to create many barcodes programmatically, customize parameters such as module size, and export the images for downstream distribution or archival. Common use cases include inventory labeling, logistics, and compliance with GS1 standards.
// Prompt: Batch process a folder of AI strings, generating GS1 DataMatrix barcodes and storing them in a ZIP archive.
// Tags: gs1, datamatrix, barcode, generation, batch, zip, aspose.barcode, png, encode

using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides a console application that creates GS1 DataMatrix barcodes from a set of AI strings,
/// saves each barcode as a PNG file in a temporary folder, and bundles all images into a ZIP archive.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Executes the batch barcode generation and ZIP packaging workflow.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // 1. Prepare a unique temporary directory for the generated barcode images.
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "GS1DataMatrixBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // --------------------------------------------------------------------
        // 2. Build a collection of sample GS1 AI strings.
        //    Each string contains a GTIN‑14 (AI 01) and a unique serial number (AI 21).
        // --------------------------------------------------------------------
        List<string> aiStrings = new List<string>();
        string gtin = "(01)01234567890128"; // valid GTIN‑14
        for (int i = 1; i <= 5; i++)
        {
            // Append a serial number AI (21) to make each code unique.
            string serial = $"(21)SN{i:D3}";
            aiStrings.Add(gtin + serial);
        }

        // --------------------------------------------------------------------
        // 3. Generate a PNG barcode image for each AI string.
        // --------------------------------------------------------------------
        List<string> generatedFiles = new List<string>();
        foreach (string codeText in aiStrings)
        {
            // Create a unique file name for the barcode image.
            string fileName = $"Barcode_{Guid.NewGuid().ToString("N")}.png";
            string filePath = Path.Combine(tempFolder, fileName);

            // Use Aspose.BarCode to generate a GS1 DataMatrix barcode.
            using (var generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, codeText))
            {
                // Optional: set the module (X) dimension to 2 points for better readability.
                generator.Parameters.Barcode.XDimension.Point = 2f;

                // Save the generated barcode as a PNG file.
                generator.Save(filePath, BarCodeImageFormat.Png);
            }

            generatedFiles.Add(filePath);
        }

        // --------------------------------------------------------------------
        // 4. Create a ZIP archive that contains all generated barcode images.
        // --------------------------------------------------------------------
        string zipPath = Path.Combine(tempFolder, "GS1DataMatrixBarcodes.zip");
        using (var zipStream = new FileStream(zipPath, FileMode.Create))
        using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create))
        {
            foreach (string file in generatedFiles)
            {
                // Add each PNG file to the archive using its file name as the entry name.
                string entryName = Path.GetFileName(file);
                archive.CreateEntryFromFile(file, entryName);
            }
        }

        // --------------------------------------------------------------------
        // 5. Output the location of the created ZIP archive.
        // --------------------------------------------------------------------
        Console.WriteLine("Generated ZIP archive:");
        Console.WriteLine(zipPath);
    }
}