// Title: Read PNG barcode and write decoded data to a text file
// Description: This example shows how to use Aspose.BarCode's BarCodeReader to decode a PNG barcode image, configure automatic X‑Dimension detection and high-quality scanning, and persist the results to an output.txt file.
// Category-Description: The sample belongs to the barcode reading and quality configuration category of Aspose.BarCode. It demonstrates the use of BarCodeReader together with QualitySettings (XDimensionMode, BarcodeQualityMode) and DecodeType to handle various symbologies. Developers often need to fine‑tune scanning parameters for reliable recognition in batch processing or automated CI pipelines, and this example illustrates a typical workflow for extracting barcode data and saving it for downstream processing.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.XDimension = XDimensionMode.Auto, set read.QualitySettings.BarcodeQuality = BarcodeQualityMode.High, call ReadBarCodes(), save results to output.txt.
// Tags: barcodereading,png,qualitysettings,xdimension,barcodequality,outputtxt,aspose.barcode,csharp

using System;
using System.IO;
using System.Linq;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a barcode from a PNG file, configuring quality settings, and writing results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode decoding and result persistence.
    /// </summary>
    static void Main()
    {
        const string inputPath = "barcode.png";
        const string outputPath = "output.txt";

        // Verify that the input image exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize the reader for all supported barcode types.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            // Attempt to set XDimension to Auto; fall back to Normal if the enum value is unavailable.
            if (Enum.TryParse<XDimensionMode>("Auto", out XDimensionMode autoMode))
                reader.QualitySettings.XDimension = autoMode;
            else
                reader.QualitySettings.XDimension = XDimensionMode.Normal;

            // Configure the reader to use high-quality scanning.
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.High;

            // Perform the barcode detection and retrieve all results.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Transform results into a string array: "Symbology:DecodedText".
            string[] lines = results
                .Select(r => $"{r.CodeTypeName}:{r.CodeText}")
                .ToArray();

            // Write the decoded information to the output file.
            try
            {
                File.WriteAllLines(outputPath, lines);
                Console.WriteLine($"Results written to {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write results: {ex.Message}");
            }
        }
    }
}