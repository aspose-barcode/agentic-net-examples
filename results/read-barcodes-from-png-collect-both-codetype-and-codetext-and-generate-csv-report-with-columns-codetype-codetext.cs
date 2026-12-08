// Title: Read barcodes from PNG and generate CSV report
// Description: Demonstrates reading all supported barcode types from a PNG image, extracting the symbology name and decoded text, and writing the results to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode reading and generation category. It showcases the use of BarcodeGenerator to create a barcode image, BarCodeReader to recognize multiple symbologies, and standard .NET I/O to produce a CSV report. Developers often need to batch‑process images, collect CodeType and CodeText, and export the data for reporting or downstream processing.
// Prompt: Read barcodes from a PNG, collect both CodeType and CodeText, and generate a CSV report with columns CodeType, CodeText.
// Tags: barcode symbology, read, csv, aspose.barcode, generation, recognition

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Sample program that generates a QR code, reads all supported barcodes from the image,
/// and writes a CSV report containing the barcode type and decoded text.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the path for the generated barcode image
        string barcodePath = Path.Combine(tempFolder, "sample.png");

        // Generate a sample QR barcode and save it as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Hello Aspose"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found: " + barcodePath);
            return;
        }

        // Prepare a list to hold CSV rows (first row is the header)
        List<string[]> records = new List<string[]>();
        records.Add(new[] { "CodeType", "CodeText" });

        // Set the decoder to recognize all supported barcode types
        BaseDecodeType decodeType = DecodeType.AllSupportedTypes;

        // Read barcodes from the generated image
        using (BarCodeReader reader = new BarCodeReader(barcodePath, decodeType))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Extract the symbology name and decoded text, handling nulls safely
                string codeType = result.CodeTypeName ?? string.Empty;
                string codeText = result.CodeText ?? string.Empty;
                records.Add(new[] { codeType, codeText });
            }
        }

        // Define the path for the CSV report
        string csvPath = Path.Combine(tempFolder, "report.csv");

        // Write the collected records to the CSV file
        using (StreamWriter writer = new StreamWriter(csvPath, false))
        {
            foreach (var record in records)
            {
                // Escape each field for CSV compliance and join with commas
                string line = string.Join(",", Array.ConvertAll(record, EscapeCsv));
                writer.WriteLine(line);
            }
        }

        Console.WriteLine("CSV report generated at: " + csvPath);
    }

    /// <summary>
    /// Escapes a CSV field by doubling quotes and surrounding the field with quotes if needed.
    /// </summary>
    /// <param name="field">The field value to escape.</param>
    /// <returns>The escaped field suitable for CSV output.</returns>
    static string EscapeCsv(string field)
    {
        if (field.Contains("\""))
            field = field.Replace("\"", "\"\"");
        if (field.Contains(",") || field.Contains("\"") || field.Contains("\n") || field.Contains("\r"))
            field = $"\"{field}\"";
        return field;
    }
}