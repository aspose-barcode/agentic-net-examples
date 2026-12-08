// Title: Decode Swiss Post Additional Service PNG and Export Service Codes
// Description: This example reads a Swiss Post Additional Service barcode image, decodes it with DecodeType.SwissPostParcel, and saves the extracted service codes to a text file.
// Category-Description: The sample belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with specific DecodeType settings to extract data from images. Typical scenarios include processing shipping labels, parcel tracking, and extracting service information from postal barcodes. Developers often need to read barcode images, interpret encoded values, and export them for further processing or integration.
// Prompt: Read a Swiss Post Additional Service PNG, decode with DecodeType.SwissPostParcel, and extract service codes to txt.
// Tags: swisspost, barcode, decode, png, txt, aspose.barcode, barcodereader, service-codes

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates decoding a Swiss Post Additional Service barcode image and writing the extracted service codes to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Reads the PNG image, decodes service codes, and writes them to a file.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths based on the current working directory
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "SwissPostAdditionalService.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "service_codes.txt");

        // Verify that the input image exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Set the decode type to handle Swiss Post parcel barcodes
        BaseDecodeType decodeType = DecodeType.SwissPostParcel;

        // Initialize the BarCodeReader with the image file and the specified decode type
        using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
        {
            // Read all barcodes present in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // Open a StreamWriter to create (or overwrite) the output text file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                // Iterate through each decoded result
                foreach (BarCodeResult result in results)
                {
                    // Write the decoded service code to the text file
                    writer.WriteLine(result.CodeText);
                    // Optionally, output the code to the console for immediate feedback
                    Console.WriteLine($"Found service code: {result.CodeText}");
                }
            }
        }

        // Inform the user that the service codes have been successfully written
        Console.WriteLine($"Service codes written to {outputPath}");
    }
}