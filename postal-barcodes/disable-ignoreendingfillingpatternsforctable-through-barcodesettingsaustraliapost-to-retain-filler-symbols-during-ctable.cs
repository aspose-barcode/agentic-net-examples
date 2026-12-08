// Title: Read Australia Post barcode from PNG and save CodeText to a file
// Description: Demonstrates disabling IgnoreEndingFillingPatternsForCTable to retain filler symbols during CTable decoding, reads an Australia Post PNG image and writes the decoded CodeText to a local text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on configuring BarcodeSettings for Australia Post symbology. It showcases how to adjust decoding options (e.g., CustomerInformationInterpretingType and IgnoreEndingFillingPatternsForCTable), read barcodes from an image, and persist the extracted CodeText. Developers working with postal barcode standards often need to fine‑tune these settings to handle specific data formats and retain all symbol information.
// Prompt: Disable IgnoreEndingFillingPatternsForCTable through BarcodeSettings.AustraliaPost to retain filler symbols during CTable decoding. Read a supplied Australia Post PNG and save CodeText to a local text file.
// Tags: australia post, barcode, reading, ctable, ignoreendingfillingpatterns, text file, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads an Australia Post barcode from a PNG image,
/// disables filler‑pattern ignoring for CTable decoding, and writes the
/// decoded CodeText to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional input and output file paths,
    /// performs barcode reading, and saves the result.
    /// </summary>
    /// <param name="args">
    /// args[0] – path to the input PNG image (default: "AustraliaPost.png").
    /// args[1] – path to the output text file (default: "AustraliaPostCodeText.txt").
    /// </param>
    static void Main(string[] args)
    {
        // Resolve input and output file paths, using defaults when arguments are missing.
        string inputPath = args.Length > 0 ? args[0] : "AustraliaPost.png";
        string outputPath = args.Length > 1 ? args[1] : "AustraliaPostCodeText.txt";

        // Verify that the input image exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Initialize the barcode reader for Australia Post symbology.
            using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AustraliaPost))
            {
                // Configure the reader to interpret customer information as CTable.
                reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.CTable;

                // Disable ignoring of ending filling patterns to retain filler symbols.
                reader.BarcodeSettings.AustraliaPost.IgnoreEndingFillingPatternsForCTable = false;

                // Perform the barcode detection.
                var results = reader.ReadBarCodes();

                // If no barcodes were found, inform the user and exit.
                if (results.Length == 0)
                {
                    Console.WriteLine("No barcode detected.");
                    return;
                }

                // Write each detected CodeText to the output file.
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    foreach (BarCodeResult result in results)
                    {
                        writer.WriteLine(result.CodeText);
                        Console.WriteLine($"Detected CodeText: {result.CodeText}");
                    }
                }

                Console.WriteLine($"CodeText saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occurred during processing.
            Console.WriteLine($"Error during barcode reading: {ex.Message}");
        }
    }
}