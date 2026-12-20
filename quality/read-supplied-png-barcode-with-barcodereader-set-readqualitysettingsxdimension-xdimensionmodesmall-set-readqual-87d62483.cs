// Title: Read PNG barcode with BarCodeReader and save results to text file
// Description: Demonstrates how to load a PNG image containing a barcode, configure quality settings, read all supported barcode types, and write the decoded values to an output text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader, QualitySettings, and DecodeType to process images. Developers commonly need to adjust XDimension and BarcodeQuality for optimal detection across various symbologies, then extract and store the decoded data. Ideal for batch processing or integration into document workflows.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.XDimension = XDimensionMode.Small, set read.QualitySettings.BarcodeQuality = BarcodeQualityMode.Normal, call ReadBarCodes(), save results to output.txt.
// Tags: barcode, png, read, qualitysettings, xdimension, barcodequality, aspose.barcode, output.txt

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a barcode from a PNG image, applies specific quality settings,
/// and writes the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input image and output text file paths
        string imagePath = "barcode.png";
        string outputPath = "output.txt";

        // Verify that the input image exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize BarCodeReader for the image, enabling detection of all supported barcode types
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Configure quality settings to improve detection for small X-dimension barcodes
            reader.QualitySettings.XDimension = XDimensionMode.Small;
            // Set overall barcode quality to normal (balanced performance and accuracy)
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Normal;

            // Perform the barcode recognition
            BarCodeResult[] results = reader.ReadBarCodes();

            // Build a string containing each result in "Type:Text" format
            var sb = new StringBuilder();
            foreach (BarCodeResult result in results)
            {
                sb.AppendLine($"{result.CodeTypeName}:{result.CodeText}");
            }

            // Write the accumulated results to the output file
            File.WriteAllText(outputPath, sb.ToString());
        }

        // Inform the user that the operation completed successfully
        Console.WriteLine($"Recognition results saved to {outputPath}");
    }
}