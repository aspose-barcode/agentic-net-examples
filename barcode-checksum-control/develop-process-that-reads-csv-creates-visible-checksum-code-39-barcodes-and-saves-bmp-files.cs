// Title: Generate Code 39 Barcodes from CSV and Save as BMP
// Description: This example reads a CSV file containing barcode data, creates Code 39 barcodes with a visible checksum, and saves each barcode as a BMP image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using BarcodeGenerator and EncodeTypes.Code39FullASCII. Typical scenarios include batch barcode creation from data sources such as CSV files, where developers need to control checksum visibility and output image format. This example belongs to the “barcode generation” collection, useful for automating asset labeling, inventory tracking, and printing workflows.
// Prompt: Develop a process that reads a CSV, creates visible‑checksum Code 39 barcodes, and saves BMP files.
// Tags: code39,barcode,generation,csv,output,bmp,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Reads barcode data from a CSV file, generates Code 39 barcodes with visible checksums,
/// and saves each barcode as a BMP image in an output folder.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs CSV parsing, barcode generation, and file output.
    /// </summary>
    static void Main()
    {
        // Determine the current working directory.
        string currentDir = Directory.GetCurrentDirectory();

        // Build the path to the input CSV file.
        string csvPath = Path.Combine(currentDir, "input.csv");

        // If the CSV does not exist, create a sample file with example data.
        if (!File.Exists(csvPath))
        {
            string[] sampleLines = {
                "12345,barcode1",
                "ABCDEF,barcode2",
                "CODE39,barcode3"
            };
            File.WriteAllLines(csvPath, sampleLines);
        }

        // Read all lines from the CSV file.
        string[] lines = File.ReadAllLines(csvPath);

        // Prepare the output folder for generated barcode images.
        string outputFolder = Path.Combine(currentDir, "Barcodes");
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        // Process each non‑empty line in the CSV.
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line))
                continue; // Skip empty lines.

            // Split the line into barcode text and output file name.
            string[] parts = line.Split(',');
            if (parts.Length < 2)
                continue; // Skip malformed lines.

            string codeText = parts[0].Trim();
            string fileName = parts[1].Trim();
            if (string.IsNullOrEmpty(codeText) || string.IsNullOrEmpty(fileName))
                continue; // Skip lines with missing data.

            // Construct the full path for the BMP output file.
            string outputPath = Path.Combine(outputFolder, fileName + ".bmp");

            // Generate the barcode with visible checksum and save as BMP.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, codeText))
            {
                generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;
                generator.Parameters.Barcode.ChecksumAlwaysShow = true;
                generator.Save(outputPath, BarCodeImageFormat.Bmp);
            }
        }

        // Inform the user that processing is complete.
        Console.WriteLine("Barcode generation completed.");
    }
}