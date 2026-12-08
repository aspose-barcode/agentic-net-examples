// Title: Decode barcodes from a PNG with inverse and complex background handling
// Description: Demonstrates reading a PNG image using Aspose.BarCode with InverseImageMode and ComplexBackgroundMode enabled, then saving the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode image preprocessing and barcode recognition category. It showcases the BarCodeReader class with QualitySettings adjustments to handle inverted colors and complex backgrounds, common scenarios when scanning barcodes from low‑contrast or noisy images. Developers often need to configure these settings to improve detection accuracy before extracting barcode data.
// Prompt: Read a supplied PNG with InverseImageMode.Enabled and ComplexBackgroundMode.Enabled, and save decoded text to a local file.
// Tags: barcode, decoding, png, inverseimage, complexbackground, aspose.barcode, file-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a PNG image with inverse and complex background settings,
/// decoding any barcodes, and writing the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs file existence check, reads barcodes,
    /// and writes decoded text to an output file.
    /// </summary>
    static void Main()
    {
        // Define input image and output text file paths
        string inputPath = "input.png";
        string outputPath = "decoded.txt";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Initialize the barcode reader for all supported barcode types
            using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
            {
                // Enable preprocessing to handle inverted colors and complex backgrounds
                reader.QualitySettings.InverseImage = InverseImageMode.Enabled;
                reader.QualitySettings.ComplexBackground = ComplexBackgroundMode.Enabled;

                // Read all barcodes present in the image
                BarCodeResult[] results = reader.ReadBarCodes();

                // If no barcodes were detected, write an empty file and inform the user
                if (results.Length == 0)
                {
                    Console.WriteLine("No barcodes detected.");
                    File.WriteAllText(outputPath, string.Empty);
                }
                else
                {
                    // Write each decoded barcode text to the output file
                    using (StreamWriter writer = new StreamWriter(outputPath, false))
                    {
                        foreach (BarCodeResult result in results)
                        {
                            writer.WriteLine(result.CodeText);
                        }
                    }

                    Console.WriteLine($"Decoded {results.Length} barcode(s). Output written to {outputPath}");
                }
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during the reading process
            Console.WriteLine($"Error during barcode reading: {ex.Message}");
        }
    }
}