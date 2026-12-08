// Title: Decode a PNG barcode using Aspose.BarCode with custom processor settings
// Description: Demonstrates reading a PNG image, decoding barcodes with the most common types, and saving the extracted text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It showcases the BarCodeReader class together with ProcessorSettings to control multithreading. Typical use cases include batch processing of images, performance tuning on multi‑core servers, and extracting barcode data for downstream systems. Developers often need to adjust core usage and thread limits to balance speed and resource consumption.
// Prompt: Read a supplied PNG using DecodeType.MostCommonTypes and BarCodeReader.ProcessorSettings (UseAllCores=false, UseOnlyThisCoresCount=4, MaxAdditionalAllowedThreads=2); save decoded text to a local file.
// Tags: barcode,decode,mostcommontypes,processorsettings,aspose.barcode,outputfile

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a PNG image, decodes any barcodes using the most common
/// decode types, and writes the decoded text values to a file. ProcessorSettings are
/// configured to limit CPU core usage and thread count for controlled multithreaded execution.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs image validation, configures the barcode reader,
    /// extracts barcode data, and persists the results.
    /// </summary>
    static void Main()
    {
        // Build absolute paths for the input image and the output text file.
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "sample.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "decoded.txt");

        // Verify that the source image exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // --------------------------------------------------------------------
        // Configure multithreaded processing settings for the barcode reader.
        // --------------------------------------------------------------------
        BarCodeReader.ProcessorSettings.UseAllCores = false;               // Do not automatically use all available cores.
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 4;         // Restrict processing to four specific cores.
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 2; // Allow up to two extra threads beyond the core count.

        // Use the predefined set of the most common barcode decode types.
        BaseDecodeType decodeType = DecodeType.MostCommonTypes;

        // Prepare a collection to hold the decoded text values.
        var decodedTexts = new System.Collections.Generic.List<string>();

        // --------------------------------------------------------------------
        // Open the image with BarCodeReader and extract all barcode results.
        // --------------------------------------------------------------------
        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            BarCodeResult[] results = reader.ReadBarCodes();
            foreach (BarCodeResult result in results)
            {
                decodedTexts.Add(result.CodeText);
                Console.WriteLine($"Found: {result.CodeTypeName} - {result.CodeText}");
            }
        }

        // --------------------------------------------------------------------
        // Persist the collected barcode texts to the output file.
        // --------------------------------------------------------------------
        try
        {
            File.WriteAllLines(outputPath, decodedTexts);
            Console.WriteLine($"Decoded texts saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}