// Title: Read barcode CodeBytes from PNG and save as hex strings
// Description: Demonstrates how to read barcodes from a PNG image, extract the raw CodeBytes, convert them to hexadecimal strings, and write the results to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading and data extraction category. It shows how to use BarCodeReader (Aspose.BarCode.BarCodeRecognition) to detect all supported symbologies, access the CodeBytes property, and process the data. Typical use cases include converting scanned barcode data to hex for logging, debugging, or downstream processing. Developers often need to combine BarCodeReader with System.Text.StringBuilder and file I/O to persist results.
// Prompt: Read barcodes from a PNG, extract CodeBytes and convert each to a hex string, then save the hex strings to a text file.
// Tags: code128, barcode, read, hex, textfile, aspose.barcode, generation, recognition

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a barcode image (if needed), reads all barcodes from the image,
/// extracts their raw byte representation, converts each to a hexadecimal string, and writes the
/// hex strings to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the input PNG image and the output text file
        string imagePath = Path.Combine(tempFolder, "sample.png");
        string outputPath = Path.Combine(tempFolder, "hex_output.txt");

        // Generate a sample Code128 barcode image if it does not already exist
        if (!File.Exists(imagePath))
        {
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
            {
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // Verify that the image file exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Input file not found: {imagePath}");
            return;
        }

        // Collect hex strings for each detected barcode
        var hexLines = new System.Collections.Generic.List<string>();

        // Read all supported barcodes from the image
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Prefer the raw CodeBytes if available
                if (result.CodeBytes != null && result.CodeBytes.Length > 0)
                {
                    var sb = new StringBuilder(result.CodeBytes.Length * 2);
                    foreach (byte b in result.CodeBytes)
                    {
                        sb.Append(b.ToString("X2"));
                    }
                    hexLines.Add(sb.ToString());
                }
                else
                {
                    // Fallback: convert the CodeText to UTF-8 bytes and then to hex
                    byte[] textBytes = Encoding.UTF8.GetBytes(result.CodeText ?? string.Empty);
                    var sb = new StringBuilder(textBytes.Length * 2);
                    foreach (byte b in textBytes)
                    {
                        sb.Append(b.ToString("X2"));
                    }
                    hexLines.Add(sb.ToString());
                }
            }
        }

        // Write the collected hex strings to the output text file
        try
        {
            File.WriteAllLines(outputPath, hexLines);
            Console.WriteLine($"Hex strings written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}