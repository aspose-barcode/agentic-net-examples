// Title: Read Swiss Post Additional Service PNG and Export Codes to Text File
// Description: Demonstrates using Aspose.BarCode's BarCodeReader with DecodeType.SwissPostParcel to read a Swiss Post Additional Service barcode image and write the extracted codes to a text file.
// Category-Description: This example belongs to the barcode reading and data extraction category of Aspose.BarCode. It showcases the BarCodeReader class together with DecodeType enumeration to recognize specific symbologies, such as Swiss Post Parcel, and retrieve the decoded text via BarCodeResult objects. Developers often need to process scanned images, extract multiple barcode values, and store them for further processing or reporting.
// Prompt: Read a Swiss Post Additional Service PNG using BarCodeReader with DecodeType.SwissPostParcel and extract codes list to txt file.
// Tags: barcode, swisspost, decode, read, file, txt, aspose.barcode, barcodereader

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a Swiss Post Additional Service PNG image,
/// extracts all decoded barcode texts using Aspose.BarCode, and writes them to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Performs barcode reading, collects non‑empty codes, and saves them to a file.
    /// </summary>
    static void Main()
    {
        // Define the input PNG file path (adjust if needed)
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "SwissPostAdditionalServiceAsIs.png");
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Define the output text file path in the same directory as the input image
        string outputPath = Path.Combine(Path.GetDirectoryName(inputPath) ?? Directory.GetCurrentDirectory(),
                                         "SwissPostAdditionalServiceCodes.txt");

        // Set the decode type to Swiss Post Parcel for this specific symbology
        BaseDecodeType decodeType = DecodeType.SwissPostParcel;

        // Initialize BarCodeReader with the image path and the chosen decode type
        using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
        {
            // Read all barcodes present in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // Collect non‑empty decoded texts
            var codes = new List<string>();
            foreach (BarCodeResult result in results)
            {
                if (!string.IsNullOrEmpty(result.CodeText))
                {
                    codes.Add(result.CodeText);
                }
            }

            // Write the extracted codes to the output text file
            try
            {
                File.WriteAllLines(outputPath, codes);
                Console.WriteLine($"Extracted {codes.Count} code(s) to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write output file: {ex.Message}");
            }
        }
    }
}