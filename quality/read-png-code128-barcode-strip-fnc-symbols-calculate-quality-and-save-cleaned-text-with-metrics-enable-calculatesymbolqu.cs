// Title: Read Code128 PNG, strip FNC symbols, calculate quality, and save metrics
// Description: Demonstrates reading a Code128 barcode from a PNG image, removing FNC characters, retrieving confidence and reading quality values, and writing the cleaned text and metrics to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition and quality assessment category. It showcases the BarCodeReader class for decoding specific symbologies, configuring BarcodeSettings (e.g., StripFNC), and accessing result properties such as Confidence, ReadingQuality, and IsoSymbolQuality. Developers use these APIs to validate barcode readability, improve scanning processes, and generate diagnostic reports.
// Prompt: Read a PNG Code128 barcode, strip FNC symbols, calculate quality, and save cleaned text with metrics. Enable CalculateSymbolQuality and persist the available IsoSymbolQuality values.
// Tags: code128, barcode, recognition, fnc, quality, metrics, aspose.barcode, png, text-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a Code128 barcode from a PNG file, stripping FNC symbols,
/// obtaining quality metrics, and writing the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode reading, processing, and output.
    /// </summary>
    static void Main()
    {
        // Define input image and output text file paths
        string inputPath = "Code128.png";
        string outputPath = "BarcodeMetrics.txt";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Initialize the barcode reader for Code128 symbology
            using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.Code128))
            {
                // Configure the reader to remove FNC symbols from the decoded text
                reader.BarcodeSettings.StripFNC = true;

                // Perform the barcode detection and retrieve all results
                BarCodeResult[] results = reader.ReadBarCodes();

                // Open a StreamWriter to create/overwrite the output file
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    if (results.Length == 0)
                    {
                        // No barcodes were found – write a message to both console and file
                        writer.WriteLine("No barcodes detected.");
                        Console.WriteLine("No barcodes detected.");
                    }
                    else
                    {
                        // Iterate through each detected barcode and write its metrics
                        foreach (BarCodeResult result in results)
                        {
                            writer.WriteLine($"CodeType: {result.CodeTypeName}");
                            writer.WriteLine($"CodeText (FNC stripped): {result.CodeText}");
                            writer.WriteLine($"Confidence: {result.Confidence}");
                            writer.WriteLine($"ReadingQuality: {result.ReadingQuality}");

                            // IsoSymbolQuality is not available in the current API version
                            writer.WriteLine("IsoSymbolQuality: N/A (property not supported)");
                            writer.WriteLine();
                        }

                        // Inform the user that processing is complete
                        Console.WriteLine($"Processed {results.Length} barcode(s). Metrics saved to {outputPath}.");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Output any unexpected errors that occur during processing
            Console.WriteLine($"Error during barcode processing: {ex.Message}");
        }
    }
}