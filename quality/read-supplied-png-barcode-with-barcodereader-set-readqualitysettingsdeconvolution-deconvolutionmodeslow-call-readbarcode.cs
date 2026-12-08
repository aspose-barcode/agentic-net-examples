// Title: Read PNG barcode with BarCodeReader and save results to a text file
// Description: Demonstrates how to read a barcode from a PNG image using Aspose.BarCode's BarCodeReader, configure deconvolution quality, and write the decoded values to an output text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode scanning and decoding category. It showcases the use of BarCodeReader, QualitySettings, and BarCodeResult classes to process images, a common task for developers building inventory, logistics, or point‑of‑sale solutions that require reliable barcode extraction from various image sources.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.Deconvolution = DeconvolutionMode.Slow, call ReadBarCodes(), save results to output.txt.
// Tags: barcode, png, read, deconvolution, slow, output, textfile, aspose.barcode, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a barcode from a PNG file, applies slow deconvolution for better quality,
/// and writes the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input image path and output text file path.
        string imagePath = "barcode.png";
        string outputPath = "output.txt";

        // Verify that the input image file exists before proceeding.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Input file not found: {imagePath}");
            return;
        }

        try
        {
            // Initialize BarCodeReader for all supported barcode types.
            using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
            {
                // Set deconvolution mode to Slow to improve detection on low‑quality images.
                reader.QualitySettings.Deconvolution = DeconvolutionMode.Slow;

                // Read all barcodes present in the image.
                BarCodeResult[] results = reader.ReadBarCodes();

                // Write each decoded barcode result to the output text file.
                using (var writer = new StreamWriter(outputPath, false))
                {
                    foreach (var result in results)
                    {
                        writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                    }
                }
            }

            // Inform the user that the results have been successfully written.
            Console.WriteLine($"Results written to {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}