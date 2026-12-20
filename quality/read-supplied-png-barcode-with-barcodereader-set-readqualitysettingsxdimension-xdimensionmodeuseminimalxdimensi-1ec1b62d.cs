// Title: Read PNG barcode with minimal X-dimension settings and save results
// Description: Demonstrates how to read a Code128 barcode from a PNG file using Aspose.BarCode's BarCodeReader, configure quality settings to use a minimal X-dimension of 5, and write the decoded values to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader, QualitySettings, and XDimensionMode for fine‑tuning detection accuracy. Developers often need to adjust X‑dimension parameters when scanning low‑resolution or tightly spaced barcodes; this snippet shows the typical pattern for configuring those settings and extracting results.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension, set read.QualitySettings.MinimalXDimension = 5, call ReadBarCodes(), save results to output.txt.
// Tags: code128, barcode recognition, png, xdimension, qualitysettings, aspose.barcode, output txt

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a barcode from a PNG image, applies minimal X-dimension quality settings,
/// and writes the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths.
        string inputPath = "barcode.png";
        string outputPath = "output.txt";

        // Verify that the input image exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Initialize BarCodeReader for Code128 symbology.
            using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.Code128))
            {
                // Configure quality settings to use a minimal X-dimension of 5 units.
                reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
                reader.QualitySettings.MinimalXDimension = 5f;

                // Perform barcode detection and retrieve all results.
                BarCodeResult[] results = reader.ReadBarCodes();

                // Write each decoded barcode to the output text file.
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    foreach (BarCodeResult result in results)
                    {
                        writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                    }
                }

                // Inform the user about the number of barcodes read and the output location.
                Console.WriteLine($"Read {results.Length} barcode(s). Results saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.WriteLine($"Error processing barcode: {ex.Message}");
        }
    }
}