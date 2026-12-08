// Title: Read QR barcodes from a TIFF file and output CSV
// Description: Demonstrates how to use Aspose.BarCode's BarCodeReader to decode QR codes embedded in a TIFF image and export the results as CSV.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, illustrating the use of BarCodeReader with a specific DecodeType (QR). It shows typical steps such as file validation, barcode reading, and result formatting. Developers working with image-based barcode extraction often need to process multi-page TIFFs, filter by symbology, and generate machine‑readable outputs like CSV for downstream processing.
// Prompt: Create BarCodeReader with TIFF file, set DecodeType to QR, invoke ReadBarCodes, iterate FoundBarCodes, produce CSV.
// Tags: qr, barcode, tiff, csv, aspose.barcode, reading, barcodereader

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads QR codes from a TIFF image and prints the results in CSV format.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Path to the source TIFF file containing QR barcodes.
        string tiffPath = "sample.tif";

        // Verify that the file exists before attempting to read it.
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine($"File not found: {tiffPath}");
            return;
        }

        // Initialize the BarCodeReader for QR decoding on the specified TIFF file.
        using (var reader = new BarCodeReader(tiffPath, DecodeType.QR))
        {
            // Perform the barcode detection and decoding.
            reader.ReadBarCodes();

            // Output CSV header.
            Console.WriteLine("CodeTypeName,CodeText");

            // Iterate through all detected barcodes and output each as a CSV line.
            foreach (var result in reader.FoundBarCodes)
            {
                // Ensure the code text is not null.
                string codeText = result.CodeText ?? string.Empty;

                // Escape commas and double quotes according to CSV rules.
                if (codeText.Contains(",") || codeText.Contains("\""))
                {
                    codeText = $"\"{codeText.Replace("\"", "\"\"")}\"";
                }

                // Write the CSV record: Code type name and escaped code text.
                Console.WriteLine($"{result.CodeTypeName},{codeText}");
            }
        }
    }
}