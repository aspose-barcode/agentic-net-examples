// Title: Read PNG barcode with BarCodeReader and save results to text file
// Description: Demonstrates how to read a barcode from a PNG image using Aspose.BarCode's BarCodeReader, adjust quality settings, and write the decoded values to an output text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It shows how to use BarCodeReader together with QualitySettings (XDimensionMode and BarcodeQualityMode) to control detection sensitivity. Typical use cases include batch processing of scanned images where performance or low‑quality scans require tuning. Developers often need to configure these settings before calling ReadBarCodes() and then persist the results.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.XDimension = XDimensionMode.Auto, set read.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low, call ReadBarCodes(), save results to output.txt.
// Tags: barcode, png, read, qualitysettings, xdimensionmode, barcodequalitymode, output, textfile, aspose.barcode, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a barcode from a PNG file, configures quality settings,
/// and writes the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output text file
        string imagePath = "barcode.png";
        string outputPath = "output.txt";

        // Verify that the input image exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize BarCodeReader for all supported barcode types
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Attempt to set XDimension to Auto if the enum value is available
            if (Enum.TryParse<XDimensionMode>("Auto", true, out XDimensionMode autoMode))
            {
                reader.QualitySettings.XDimension = autoMode;
            }
            else
            {
                Console.WriteLine("XDimensionMode.Auto is not supported in this version; using default setting.");
            }

            // Reduce detection quality to improve performance on low‑quality scans
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low;

            // Perform the barcode recognition
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded barcode to the output file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }

            // Inform the user about the operation outcome
            Console.WriteLine($"Read {results.Length} barcode(s). Results saved to {outputPath}.");
        }
    }
}