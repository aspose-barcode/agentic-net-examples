// Title: Read Han Xin barcode from TIFF and export to CSV
// Description: Demonstrates how to load a TIFF image containing a Han Xin barcode, decode it using Aspose.BarCode, and write the extracted CodeText values to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading category. It showcases the BarCodeReader class with a specific DecodeType (HanXin) to extract data from images. Typical use cases include batch processing of scanned documents, inventory management, and data migration where barcodes need to be read and stored in a structured format such as CSV. Developers often need to handle file validation, iterate over multiple barcode results, and perform simple CSV escaping.
// Prompt: Read a previously saved Han Xin TIFF image with BarCodeReader and write the decoded CodeText to a CSV file.
// Tags: hanxin, tiff, barcode, reading, csv, aspose.barcode, decode

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads Han Xin barcodes from a TIFF image and writes the decoded text to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional input image path and output CSV path, decodes barcodes, and writes results.
    /// </summary>
    /// <param name="args">Command‑line arguments: [0] = image path, [1] = CSV output path.</param>
    static void Main(string[] args)
    {
        // Determine input and output paths (use defaults if not provided)
        string imagePath = args.Length > 0 ? args[0] : "hanxin.tiff";
        string csvPath = args.Length > 1 ? args[1] : "decoded.csv";

        // Validate that the image file exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Attempt to create/overwrite the CSV file and write decoded data
        try
        {
            using (var writer = new StreamWriter(csvPath, false, Encoding.UTF8))
            {
                // Write CSV header row
                writer.WriteLine("CodeText");

                // Set the decode type to Han Xin and initialize the reader
                BaseDecodeType decodeType = DecodeType.HanXin;
                using (var reader = new BarCodeReader(imagePath, decodeType))
                {
                    // Read all barcodes present in the image
                    BarCodeResult[] results = reader.ReadBarCodes();

                    // Handle case where no barcodes are found
                    if (results == null || results.Length == 0)
                    {
                        Console.WriteLine("No barcodes detected.");
                    }
                    else
                    {
                        // Iterate through each detected barcode
                        foreach (BarCodeResult result in results)
                        {
                            // Retrieve the decoded text, ensuring a non‑null value
                            string codeText = result.CodeText ?? string.Empty;

                            // Simple CSV escaping for double quotes
                            if (codeText.Contains("\""))
                                codeText = $"\"{codeText.Replace("\"", "\"\"")}\"";

                            // Write the escaped text as a new CSV line
                            writer.WriteLine(codeText);
                            Console.WriteLine($"Decoded: {result.CodeText}");
                        }
                    }
                }
            }

            Console.WriteLine($"Decoded data written to: {csvPath}");
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.WriteLine($"Error processing file: {ex.Message}");
        }
    }
}