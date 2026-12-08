// Title: Decode Swiss Post International Mail barcode and export to CSV
// Description: Demonstrates how to read a Swiss Post International Mail PNG image, decode the Swiss Post Parcel barcode, and write the extracted identifier to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the use of BarCodeReader with DecodeType.SwissPostParcel. Developers commonly need to extract postal barcode data from scanned images for logistics, tracking, and data integration, and then export the results to common formats like CSV for downstream processing.
// Prompt: Read a Swiss Post International Mail PNG, decode with DecodeType.SwissPostParcel, and save decoded identifier to CSV.
// Tags: swisspost, barcode, decode, csv, aspose.barcode, barcoderecognition

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program that decodes Swiss Post International Mail barcodes from an image and writes the results to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads the input PNG, decodes barcodes, and creates a CSV file with the decoded values.
    /// </summary>
    static void Main()
    {
        // Path to the source PNG image containing the Swiss Post barcode (adjust as needed)
        string inputImagePath = "SwissPostInternationalMail.png";

        // Destination path for the generated CSV file
        string outputCsvPath = "DecodedSwissPost.csv";

        // Verify that the input image exists before attempting to read it
        if (!File.Exists(inputImagePath))
        {
            Console.WriteLine($"Input file not found: {inputImagePath}");
            return;
        }

        // Specify the decode type that matches Swiss Post Parcel barcodes
        BaseDecodeType decodeType = DecodeType.SwissPostParcel;

        // Initialize the barcode reader with the image path and the chosen decode type
        using (var reader = new BarCodeReader(inputImagePath, decodeType))
        {
            // Perform the barcode detection and retrieve all results
            BarCodeResult[] results = reader.ReadBarCodes();

            // Build CSV content: header followed by one line per decoded barcode
            var sb = new StringBuilder();
            sb.AppendLine("File,CodeText");

            foreach (var result in results)
            {
                // Append the file name and the decoded text for each barcode
                sb.AppendLine($"{Path.GetFileName(inputImagePath)},{result.CodeText}");
            }

            // Write the CSV data to the output file (header is written even if no barcodes were found)
            File.WriteAllText(outputCsvPath, sb.ToString());

            Console.WriteLine($"Decoded {results.Length} barcode(s). CSV saved to {outputCsvPath}");
        }
    }
}