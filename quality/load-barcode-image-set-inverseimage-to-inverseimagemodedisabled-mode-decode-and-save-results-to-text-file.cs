// Title: Decode Barcode Image with Inverse Image Disabled and Save Results
// Description: Loads a barcode image, disables inverse image processing, decodes any barcodes, and writes the decoded data to a text file.
// Category-Description: This example demonstrates how to use Aspose.BarCode's BarCodeReader to recognize barcodes in an image. It focuses on configuring QualitySettings, specifically the InverseImage property, to control image preprocessing. Typical scenarios include batch processing of scanned documents where inverse image handling must be disabled to improve recognition accuracy. Developers working with barcode scanning, image preprocessing, and result export will find this pattern useful.
// Prompt: Load a barcode image, set InverseImage to InverseImageMode.Disabled mode, decode, and save results to a text file.
// Tags: barcode, decoding, inverseimage, disabled, textfile, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates loading a barcode image, disabling inverse image processing,
/// decoding the barcode(s), and writing the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs the barcode decoding workflow.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output text file
        string inputImagePath = "barcode.png";
        string outputTextPath = "decoded_results.txt";

        // Verify that the input image exists before proceeding
        if (!File.Exists(inputImagePath))
        {
            Console.WriteLine($"Input file not found: {inputImagePath}");
            return;
        }

        try
        {
            // Initialize the barcode reader for the specified image
            using (BarCodeReader reader = new BarCodeReader(inputImagePath))
            {
                // Disable inverse image processing to prevent automatic inversion
                reader.QualitySettings.InverseImage = InverseImageMode.Disabled;

                // Perform barcode detection and retrieve all results
                BarCodeResult[] results = reader.ReadBarCodes();

                // Write decoding results to the output text file
                using (StreamWriter writer = new StreamWriter(outputTextPath, false))
                {
                    if (results.Length == 0)
                    {
                        writer.WriteLine("No barcodes detected.");
                    }
                    else
                    {
                        foreach (BarCodeResult result in results)
                        {
                            writer.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                        }
                    }
                }

                Console.WriteLine($"Decoding completed. Results saved to {outputTextPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.WriteLine($"Error during barcode processing: {ex.Message}");
        }
    }
}