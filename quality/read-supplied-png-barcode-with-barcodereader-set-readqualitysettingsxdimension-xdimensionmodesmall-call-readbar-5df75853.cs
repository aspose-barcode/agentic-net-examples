// Title: Read PNG barcode and save results to text file
// Description: Demonstrates using Aspose.BarCode BarCodeReader to read all supported barcode types from a PNG image, configure X‑Dimension for small modules, and write the decoded values to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to configure quality settings (XDimension) and perform batch reading with BarCodeReader. Typical use cases include processing scanned images, extracting multiple symbologies, and persisting results for downstream processing. Developers often need to adjust XDimension for small‑module barcodes and iterate over BarCodeResult objects.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.XDimension = XDimensionMode.Small, call ReadBarCodes(), save results to output.txt.
// Tags: barcode, png, read, xdimension, small, aspose.barcode, barcodereader, output, txt

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads barcodes from a PNG image using Aspose.BarCode,
/// applies a small X‑Dimension quality setting, and writes the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input image and output text file paths.
        string imagePath = "barcode.png";
        string outputPath = "output.txt";

        // Verify that the input image file exists before attempting to read.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        try
        {
            // Initialize BarCodeReader for the image, supporting all barcode types.
            using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
            {
                // Set the X‑Dimension quality setting to Small for better recognition of small‑module barcodes.
                reader.QualitySettings.XDimension = XDimensionMode.Small;

                // Perform the barcode reading operation; returns an array of results.
                BarCodeResult[] results = reader.ReadBarCodes();

                // Build a string containing each barcode type and its decoded text.
                var sb = new StringBuilder();
                foreach (BarCodeResult result in results)
                {
                    sb.AppendLine($"{result.CodeTypeName}:{result.CodeText}");
                }

                // Write the accumulated results to the specified output file.
                File.WriteAllText(outputPath, sb.ToString());

                // Inform the user about the number of barcodes read and the output location.
                Console.WriteLine($"Read {results.Length} barcode(s). Results saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during the reading process.
            Console.WriteLine($"Error during barcode reading: {ex.Message}");
        }
    }
}