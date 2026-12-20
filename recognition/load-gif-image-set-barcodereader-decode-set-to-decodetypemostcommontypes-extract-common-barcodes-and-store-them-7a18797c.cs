// Title: Extract common barcodes from a GIF image and save to CSV
// Description: Demonstrates loading a GIF image, using BarCodeReader with DecodeType.MostCommonTypes to detect common barcode symbologies, and writing the results to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to read barcodes from image files using the BarCodeReader class. It shows typical usage of DecodeType to limit scanning to the most common symbologies, and how to export detection results to a CSV format. Developers working with barcode scanning, batch processing, or data extraction will find this pattern useful for quick integration.
// Prompt: Load a GIF image, set BarCodeReader decode set to DecodeType.MostCommonTypes, extract common barcodes, and store them in common.csv.
// Tags: barcode, gif, decode, mostcommontypes, csv, aspose.barcode, barcodereader, barcodegeneration

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that reads barcodes from a GIF image and writes them to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates a sample GIF if needed, reads barcodes, and outputs results to common.csv.
    /// </summary>
    static void Main()
    {
        // Define the path for the sample GIF image in the temporary folder.
        string imagePath = Path.Combine(Path.GetTempPath(), "sample.gif");

        // Generate a sample barcode image if it does not already exist.
        if (!File.Exists(imagePath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
            {
                generator.Save(imagePath, BarCodeImageFormat.Gif);
            }
        }

        // Define the output CSV file path in the current working directory.
        string csvPath = Path.Combine(Directory.GetCurrentDirectory(), "common.csv");

        // Create a StreamWriter to write the CSV header and barcode data.
        using (var writer = new StreamWriter(csvPath, false))
        {
            // Write CSV column headers.
            writer.WriteLine("CodeTypeName,CodeText");

            // Initialize BarCodeReader to decode only the most common barcode types.
            using (var reader = new BarCodeReader(imagePath, DecodeType.MostCommonTypes))
            {
                // Iterate through all detected barcodes in the image.
                foreach (var result in reader.ReadBarCodes())
                {
                    // Write each barcode's type name and text to the CSV file.
                    writer.WriteLine($"{result.CodeTypeName},{result.CodeText}");
                }
            }
        }

        // Inform the user where the CSV file has been saved.
        Console.WriteLine($"Barcodes written to {csvPath}");
    }
}