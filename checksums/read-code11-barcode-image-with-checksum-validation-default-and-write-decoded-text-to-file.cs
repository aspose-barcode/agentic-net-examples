// Title: Read Code11 barcode with checksum validation and save result
// Description: Demonstrates how to read a Code11 barcode image, validate its checksum using the default setting, and write the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the use of BarCodeReader, DecodeType, and checksum validation. Typical use cases include extracting data from Code11 symbology in inventory or logistics applications, where developers need to verify barcode integrity and store the decoded information for further processing. The example illustrates common steps such as loading an image, configuring reader settings, handling results, and persisting output.
// Prompt: Read a Code11 barcode image with checksum validation Default and write decoded text to a file.
// Tags: code11, barcode, checksum, decoding, file-output, aspose.barcode, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a Code11 barcode from an image, validates its checksum,
/// and writes the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input image path and output text file path.
        string inputPath = "Code11.png";
        string outputPath = "decoded.txt";

        // Verify that the input file exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Specify the barcode symbology to decode (Code11).
        BaseDecodeType decodeType = DecodeType.Code11;

        // Initialize the barcode reader with the image and decode type.
        using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
        {
            // Set checksum validation to the default behavior.
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

            // Perform the barcode reading operation.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Check if any barcode was detected and the decoded text is not empty.
            if (results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText))
            {
                // Retrieve the decoded text from the first result.
                string decodedText = results[0].CodeText;

                // Write the decoded text to the specified output file.
                File.WriteAllText(outputPath, decodedText);
                Console.WriteLine($"Decoded text written to {outputPath}");
            }
            else
            {
                Console.WriteLine("No barcode detected or decoded text is empty.");
            }
        }
    }
}