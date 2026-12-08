// Title: Read 1D Barcodes from BMP Image and Save Results to Text File
// Description: Demonstrates loading a BMP image, scanning it for 1D barcodes using Aspose.BarCode, and writing each decoded symbology and value to a plain‑text file.
// Category-Description: This example belongs to the barcode decoding category of Aspose.BarCode, illustrating how to use the BarCodeReader class together with DecodeType to extract 1‑dimensional symbologies from image files. Typical scenarios include batch processing of scanned documents, inventory verification, and automated data capture where developers need to read barcodes from raster graphics and persist the results. The snippet shows common patterns such as file existence validation, exception handling, and result serialization.
// Prompt: Load a BMP image, use DecodeType.Types1D as scan set, read 1D barcodes, and write results to 1d_results.txt.
// Tags: barcode, 1d, decode, bmp, aspose.barcode, barcodereader, decode type, file output, result serialization

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program that reads 1D barcodes from a BMP image and writes the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Performs image validation, barcode decoding, and result writing.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output text file
        string imagePath = "input.bmp";
        string outputPath = "1d_results.txt";

        // Verify that the input BMP file exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        try
        {
            // Initialize the barcode reader with the image and restrict scanning to 1D symbologies
            using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Types1D))
            {
                // Decode all barcodes found in the image
                BarCodeResult[] results = reader.ReadBarCodes();

                // Prepare lines in the format "Symbology:Value" for each decoded barcode
                string[] lines = new string[results.Length];
                for (int i = 0; i < results.Length; i++)
                {
                    lines[i] = $"{results[i].CodeTypeName}:{results[i].CodeText}";
                }

                // Write the formatted results to the output text file
                File.WriteAllLines(outputPath, lines);
                Console.WriteLine($"Decoded {results.Length} barcode(s). Results written to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during the decoding process
            Console.WriteLine($"Error during barcode reading: {ex.Message}");
        }
    }
}