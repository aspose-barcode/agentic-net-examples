// Title: Read DataBar Expanded barcode fields from a JPEG image
// Description: Demonstrates how to decode a DataBar Expanded barcode in a JPEG file and extract AI (Application Identifier) and numeric value pairs.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with DecodeType.DatabarExpanded. It shows typical steps such as loading an image, initializing the reader, iterating over detected barcodes, and parsing the CodeText for AI/value pairs—common tasks for developers integrating barcode scanning into .NET applications.
// Prompt: Read DataBar expanded data fields and numeric values from a JPEG image.
// Tags: databar, expanded, barcode, recognition, jpeg, aicode, aspnet, aspose.barcode

using System;
using System.IO;
using System.Text.RegularExpressions;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading DataBar Expanded barcode data from a JPEG image and extracting AI/value pairs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the image, decodes DataBar Expanded barcodes, and prints extracted information.
    /// </summary>
    static void Main()
    {
        // Path to the JPEG image containing the DataBar Expanded barcode
        string imagePath = "databar_expanded.jpg";

        // Verify that the image file exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Specify the barcode type to look for: DataBar Expanded
        BaseDecodeType decodeType = DecodeType.DatabarExpanded;

        // Initialize the barcode reader with the image path and the desired decode type
        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            // Iterate through all detected barcodes in the image
            foreach (var result in reader.ReadBarCodes())
            {
                // Output basic barcode information
                Console.WriteLine($"CodeTypeName: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");

                // Extract AI (Application Identifier) and numeric value pairs from the CodeText
                // Example format: (01)12345678901231(3103)001500
                var matches = Regex.Matches(result.CodeText, @"\((\d{2,4})\)(\d+)");
                foreach (Match match in matches)
                {
                    string ai = match.Groups[1].Value;      // Application Identifier
                    string value = match.Groups[2].Value;   // Corresponding numeric value
                    Console.WriteLine($"AI: {ai}, Value: {value}");
                }

                Console.WriteLine(); // Separate output for each barcode
            }
        }
    }
}