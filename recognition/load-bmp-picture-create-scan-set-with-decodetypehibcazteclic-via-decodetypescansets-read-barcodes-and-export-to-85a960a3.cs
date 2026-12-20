// Title: Read HIBC Aztec LIC barcodes from BMP and export to CSV
// Description: Demonstrates loading a BMP image, scanning it for HIBC Aztec LIC barcodes using Aspose.BarCode, and writing the results to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with specific DecodeType scan sets. It shows typical use cases such as loading an image, selecting a barcode symbology via DecodeType, reading multiple barcodes, and exporting results to a CSV file. Developers working with barcode scanning, custom decode sets, and data export will find these patterns useful.
// Prompt: Load a BMP picture, create scan set with DecodeType.HIBCAztecLIC via DecodeType.ScanSets, read barcodes, and export to hibc_scan.csv.
// Tags: hibc, aztec, lic, barcode, scan, csv, aspose.barcode, barcodereader, decodetype

using System;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads HIBC Aztec LIC barcodes from a BMP image
/// and writes the detection results to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path to the input BMP image located in the current directory.
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "input.bmp");
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Use reflection to obtain the DecodeType.HIBCAztecLIC field.
        // This approach avoids compile‑time dependency on a specific enum value.
        Type decodeTypeClass = typeof(DecodeType);
        FieldInfo field = decodeTypeClass.GetField("HIBCAztecLIC");
        if (field == null)
        {
            Console.WriteLine("DecodeType.HIBCAztecLIC is not available in this Aspose.BarCode version.");
            return;
        }

        // Retrieve the BaseDecodeType instance representing HIBCAztecLIC.
        BaseDecodeType decodeType = field.GetValue(null) as BaseDecodeType;
        if (decodeType == null)
        {
            Console.WriteLine("Failed to retrieve DecodeType.HIBCAztecLIC value.");
            return;
        }

        // Initialize the BarCodeReader with the image path and the specific decode type.
        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            BarCodeResult[] results;
            try
            {
                // Perform the barcode scanning operation.
                results = reader.ReadBarCodes();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during barcode reading: {ex.Message}");
                return;
            }

            // Define the output CSV file path in the current directory.
            string csvPath = Path.Combine(Directory.GetCurrentDirectory(), "hibc_scan.csv");
            try
            {
                // Write the scan results to the CSV file.
                using (StreamWriter writer = new StreamWriter(csvPath, false))
                {
                    writer.WriteLine("CodeTypeName,CodeText");
                    foreach (BarCodeResult result in results)
                    {
                        // Escape double quotes in the barcode text for CSV compliance.
                        string codeText = result.CodeText?.Replace("\"", "\"\"");
                        writer.WriteLine($"\"{result.CodeTypeName}\",\"{codeText}\"");
                    }
                }
                Console.WriteLine($"Results written to {csvPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing CSV file: {ex.Message}");
            }
        }
    }
}