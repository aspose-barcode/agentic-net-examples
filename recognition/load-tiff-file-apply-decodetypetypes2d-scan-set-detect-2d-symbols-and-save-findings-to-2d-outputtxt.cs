// Title: Decode 2D barcodes from a multi-page TIFF file
// Description: Demonstrates loading a TIFF image, scanning for 2D barcode symbols using the Types2D decode set, and writing the results to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with specific DecodeType settings to detect 2D symbologies such as QR Code, Data Matrix, and PDF417. Typical use cases include batch processing of scanned documents or multi-page image files where only 2D barcodes are of interest. Developers often need to extract barcode data programmatically and store it for further processing or reporting.
// Prompt: Load a TIFF file, apply DecodeType.Types2D scan set, detect 2D symbols, and save findings to 2d_output.txt.
// Tags: barcode, 2d, tiff, decode, types2d, aspose.barcode, barcodereader, fileoutput

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a TIFF file, detects 2D barcodes using the Types2D decode set,
/// and writes each detected symbol's type and text to an output text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts an optional command‑line argument specifying the path to the TIFF file.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the TIFF file path.</param>
    static void Main(string[] args)
    {
        // Determine the input TIFF path: use the first argument if provided, otherwise default to "sample.tif".
        string tiffPath = args.Length > 0 ? args[0] : "sample.tif";

        // Define the output text file that will contain detection results.
        string outputPath = "2d_output.txt";

        // Verify that the specified TIFF file exists before attempting to read it.
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine($"File not found: {tiffPath}");
            return;
        }

        try
        {
            // Initialize BarCodeReader with the TIFF file and the Types2D decode set to focus on 2D symbols.
            using (BarCodeReader reader = new BarCodeReader(tiffPath, DecodeType.Types2D))
            {
                // Collect each barcode result as a formatted string.
                var lines = new System.Collections.Generic.List<string>();

                // Iterate through all detected barcodes in the image.
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Format: "CodeTypeName:CodeText"
                    lines.Add($"{result.CodeTypeName}:{result.CodeText}");
                }

                // Write all detection results to the output file, one per line.
                File.WriteAllLines(outputPath, lines);
                Console.WriteLine($"Detection complete. Results saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during barcode detection.
            Console.WriteLine($"Error during barcode detection: {ex.Message}");
        }
    }
}