// Title: Read QR barcodes from a multi-page TIFF and save results to a text file
// Description: Demonstrates how to instantiate BarCodeReader with a TIFF stream, limit decoding to QR symbology, extract barcode texts, and write them to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showing how to work with multi-page image streams using BarCodeReader, DecodeType, and BarCodeResult. Typical use cases include batch processing of scanned documents, extracting QR codes from TIFF files, and persisting results for downstream processing. Developers often need to configure MultiDecodeType, handle multi-page images, and export decoded data.
// Prompt: Instantiate BarCodeReader from TIFF stream, assign MultiDecodeType QR only, read barcodes, store text file.
// Tags: barcode, qr, tiff, read, multidecode, aspose.barcode, file-output, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that reads QR barcodes from a TIFF file using Aspose.BarCode
/// and writes the decoded texts to a plain‑text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the input TIFF file path (adjust as needed)
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.tif");

        // Define the output text file path where decoded barcode texts will be saved
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcodes.txt");

        // Verify that the input file exists before attempting to read it
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Collection to hold decoded barcode texts
        List<string> decodedTexts = new List<string>();

        // Open the TIFF file as a stream and create a BarCodeReader that decodes only QR codes
        using (FileStream fs = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            // The DecodeType.QR parameter restricts recognition to QR symbology
            using (BarCodeReader reader = new BarCodeReader(fs, DecodeType.QR))
            {
                // Read all barcodes on the current page (or across pages) of the TIFF
                BarCodeResult[] results = reader.ReadBarCodes();

                // Process each detected barcode
                foreach (BarCodeResult result in results)
                {
                    Console.WriteLine($"Detected: {result.CodeTypeName} - {result.CodeText}");
                    decodedTexts.Add(result.CodeText);
                }
            }
        }

        // Write the collected barcode texts to the output file
        try
        {
            File.WriteAllLines(outputPath, decodedTexts);
            Console.WriteLine($"Decoded barcode texts saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}