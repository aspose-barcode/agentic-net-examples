// Title: Read a PNG barcode with high-quality settings and save results to a text file
// Description: Demonstrates using Aspose.BarCode's BarCodeReader to decode a PNG image, configure quality settings for minimal X-dimension and high barcode quality, and write the decoded values to an output file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to configure BarCodeReader.QualitySettings (XDimensionMode, MinimalXDimension, BarcodeQualityMode) for improved detection accuracy. Typical use cases include batch processing of scanned barcodes where precision is critical. Developers often need to adjust these settings to handle low‑resolution or poorly printed barcodes, and then export results for further processing.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension, set read.QualitySettings.MinimalXDimension = 1, read.QualitySettings.BarcodeQuality = BarcodeQualityMode.High, call ReadBarCodes(), save results to output.txt.
// Tags: barcode,read,qualitysettings,output,aspose.barcode,aspose.barcoderecognition

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a barcode from a PNG file using Aspose.BarCode,
/// applies high‑quality decoding settings, and writes the results to a text file.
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

        // Verify that the input image exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Use all supported barcode symbologies for decoding.
        BaseDecodeType decodeType = DecodeType.AllSupportedTypes;

        // Initialize the BarCodeReader with the image path and decode type.
        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            // Configure quality settings to improve detection on low‑resolution images.
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 1f;
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.High;

            // Perform the barcode reading operation.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Build a string containing each decoded barcode's type and text.
            var sb = new StringBuilder();
            foreach (BarCodeResult result in results)
            {
                sb.AppendLine($"{result.CodeTypeName}:{result.CodeText}");
            }

            // Attempt to write the results to the specified output file.
            try
            {
                File.WriteAllText(outputPath, sb.ToString());
                Console.WriteLine($"Results written to {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write output file: {ex.Message}");
            }
        }
    }
}