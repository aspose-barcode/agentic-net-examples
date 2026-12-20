// Title: Read PNG Code128 Barcode with Minimal X-Dimension Settings
// Description: Demonstrates how to read a Code128 barcode from a PNG file using Aspose.BarCode's BarCodeReader, configure quality settings to use a minimal X-dimension, and write the decoded results to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader, DecodeType, and QualitySettings for fine‑tuning barcode detection. Typical scenarios include processing scanned images where barcode size varies, requiring minimal X‑dimension constraints to improve detection accuracy. Developers often need to adjust XDimensionMode and MinimalXDimension to handle low‑resolution or tightly spaced barcodes.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension, set read.QualitySettings.MinimalXDimension = 1, call ReadBarCodes(), save results to output.txt.
// Tags: code128, barcode reading, png, txt output, qualitysettings, xdimension, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a Code128 barcode from a PNG image,
/// applies minimal X‑dimension quality settings, and writes the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input PNG file and output text file paths.
        string inputPath = "barcode.png";
        string outputPath = "output.txt";

        // Verify that the input file exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize BarCodeReader for Code128 symbology.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.Code128))
        {
            // Configure quality settings to use the minimal X‑dimension mode.
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 1;

            // Perform barcode detection and retrieve all results.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Prepare lines to be written to the output file.
            List<string> lines = new List<string>();
            if (results != null && results.Length > 0)
            {
                // Append each detected barcode's type and text.
                foreach (BarCodeResult result in results)
                {
                    lines.Add($"{result.CodeTypeName}:{result.CodeText}");
                }
            }
            else
            {
                // Indicate that no barcodes were found.
                lines.Add("No barcodes found.");
            }

            // Write the results to the specified output file.
            File.WriteAllLines(outputPath, lines);
            Console.WriteLine($"Results written to {outputPath}");
        }
    }
}