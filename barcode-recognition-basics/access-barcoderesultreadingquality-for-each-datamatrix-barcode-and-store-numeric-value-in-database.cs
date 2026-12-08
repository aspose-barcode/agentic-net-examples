// Title: Read DataMatrix barcode ReadingQuality and export to CSV (database simulation)
// Description: This example generates DataMatrix barcodes, reads each image, extracts the ReadingQuality metric, and stores the values in a CSV file that simulates database insertion.
// Category-Description: Aspose.BarCode examples for barcode generation and recognition. This sample showcases the use of BarcodeGenerator for creating DataMatrix symbols and BarCodeReader for decoding them. Developers often need to assess scan quality via BarCodeResult.ReadingQuality and persist the metric for analytics or quality control, typically using database storage. The code demonstrates a straightforward approach using core Aspose.BarCode classes.
// Prompt: Access BarCodeResult.ReadingQuality for each DataMatrix barcode and store the numeric value in a database.
// Tags: datamatrix, readingquality, barcode, generation, recognition, csv, database, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating DataMatrix barcodes, reading their ReadingQuality, and persisting the results.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates barcodes, reads them, extracts ReadingQuality, and writes to a CSV file.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder to store generated barcode images and the output CSV.
        string tempFolder = Path.Combine(Path.GetTempPath(), "DataMatrixDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Sample data strings that will be encoded into DataMatrix barcodes.
        List<string> texts = new List<string> { "ABC123", "DataMatrixTest", "1234567890" };
        List<string> imagePaths = new List<string>();

        // ----------------------------------------------------------------------
        // Generate DataMatrix barcode images for each sample text.
        // ----------------------------------------------------------------------
        foreach (string txt in texts)
        {
            string imgPath = Path.Combine(tempFolder, txt + ".png");
            using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DataMatrix, txt))
            {
                // Set the module size (pixel dimension) for better readability.
                gen.Parameters.Barcode.XDimension.Pixels = 4;
                gen.Save(imgPath, BarCodeImageFormat.Png);
            }
            imagePaths.Add(imgPath);
        }

        // Path of the CSV file that will act as a stand‑in for a database table.
        string outputCsv = Path.Combine(tempFolder, "ReadingQuality.csv");

        // ----------------------------------------------------------------------
        // Read each barcode image, extract ReadingQuality, and write to CSV.
        // ----------------------------------------------------------------------
        using (StreamWriter writer = new StreamWriter(outputCsv, false))
        {
            // Write CSV header.
            writer.WriteLine("FileName,ReadingQuality");

            foreach (string imgPath in imagePaths)
            {
                if (!File.Exists(imgPath))
                {
                    Console.WriteLine($"File not found: {imgPath}");
                    continue;
                }

                // Initialize the reader for DataMatrix symbology.
                using (BarCodeReader reader = new BarCodeReader(imgPath, DecodeType.DataMatrix))
                {
                    // Iterate through all detected barcodes in the image.
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        // Process only DataMatrix results (extra safety check).
                        if (result.CodeTypeName.Equals("DataMatrix", StringComparison.OrdinalIgnoreCase))
                        {
                            double quality = result.ReadingQuality;
                            writer.WriteLine($"{Path.GetFileName(imgPath)},{quality}");
                            Console.WriteLine($"Processed {Path.GetFileName(imgPath)} - ReadingQuality: {quality}");
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Reading qualities saved to: {outputCsv}");

        // Note: In a real scenario, replace the CSV file write with actual database insertion logic.
    }
}