// Title: Read PNG barcode with minimal X-dimension settings and save results
// Description: Demonstrates how to read a barcode from a PNG image using Aspose.BarCode's BarCodeReader, configure quality settings to use a minimal X-dimension, and write the decoded results to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader, QualitySettings, and XDimensionMode for fine‑tuning barcode detection. Developers often need to adjust X‑dimension parameters to improve recognition of low‑resolution or tightly spaced barcodes. The snippet shows typical steps: loading an image, setting quality options, reading all supported symbologies, and persisting results.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension, set read.QualitySettings.MinimalXDimension = 2, call ReadBarCodes(), save results to output.txt.
// Tags: barcode, png, read, qualitysettings, xdimension, minimalxdimension, aspose.barcode, barcodereader, output.txt

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a barcode from a PNG file using Aspose.BarCode,
/// applies minimal X-dimension quality settings, and writes the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build full paths for the input image and the output text file.
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.txt");

        // Verify that the input PNG file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Input file not found: {imagePath}");
            return;
        }

        // Use all supported barcode symbologies for decoding.
        BaseDecodeType decodeType = DecodeType.AllSupportedTypes;

        // Initialize the BarCodeReader with the image path and decode type.
        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            // Configure quality settings to use the minimal X-dimension mode.
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            // Set the minimal X-dimension value (in pixels) to 2.
            reader.QualitySettings.MinimalXDimension = 2;

            // Perform the barcode reading operation.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write the decoding results to the output text file.
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine($"Barcodes read: {results.Length}");
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }
        }

        // Inform the user that the process has completed successfully.
        Console.WriteLine($"Reading completed. Results saved to {outputPath}");
    }
}