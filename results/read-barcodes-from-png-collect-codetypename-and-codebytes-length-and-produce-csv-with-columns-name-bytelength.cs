// Title: Read barcodes from PNG and export details to CSV
// Description: Demonstrates how to read all supported barcodes from a PNG image, retrieve each barcode's type name and raw byte length, and write the information to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode reading and generation category. It showcases the use of BarCodeReader for decoding, BarCodeResult for accessing barcode metadata, and BarcodeGenerator for creating sample images. Typical scenarios include batch processing of scanned documents, inventory verification, and data extraction pipelines where developers need to collect barcode characteristics and export them for reporting or further analysis.
// Prompt: Read barcodes from a PNG, collect CodeTypeName and CodeBytes length, and produce a CSV with columns Name, ByteLength.
// Tags: barcode symbology, read, csv, aspose.barcode, generation, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads barcodes from a PNG file, extracts each barcode's type name and byte length,
/// and writes the results to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Paths for the input PNG and the output CSV report
        string inputPath = "barcode.png";
        string csvPath = "barcode_report.csv";

        // Ensure the input PNG exists; generate a sample QR code if it is missing
        if (!File.Exists(inputPath))
        {
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample"))
            {
                generator.Save(inputPath, BarCodeImageFormat.Png);
            }
        }

        // Read all supported barcodes from the PNG image
        BarCodeResult[] results;
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            results = reader.ReadBarCodes();
        }

        // Write the extracted information to a CSV file with columns Name and ByteLength
        using (StreamWriter writer = new StreamWriter(csvPath, false))
        {
            writer.WriteLine("Name,ByteLength");
            foreach (BarCodeResult result in results)
            {
                int byteLength = result.CodeBytes != null ? result.CodeBytes.Length : 0;
                writer.WriteLine($"{result.CodeTypeName},{byteLength}");
            }
        }

        // Inform the user about the processing outcome
        Console.WriteLine($"Processed {results.Length} barcode(s). CSV saved to '{csvPath}'.");
    }
}