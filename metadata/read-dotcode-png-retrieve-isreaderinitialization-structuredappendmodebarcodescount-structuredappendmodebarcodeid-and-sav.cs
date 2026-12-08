// Title: Read DotCode barcode metadata and save to text file
// Description: Demonstrates how to load a DotCode PNG image, extract specific extended properties (IsReaderInitialization, StructuredAppendModeBarcodesCount, StructuredAppendModeBarcodeId) and write them to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with DecodeType.DotCode and accessing extended DotCode properties via the BarCodeResult. Developers often need to retrieve detailed barcode metadata for validation, inventory, or data processing tasks. The sample shows typical file handling, error management, and property extraction using Aspose.BarCode for .NET.
// Prompt: Read the DotCode PNG, retrieve IsReaderInitialization, StructuredAppendModeBarcodesCount, StructuredAppendModeBarcodeId and save to text file.
// Tags: dotcode, barcode, metadata, extraction, text file, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a DotCode barcode from an image, extracting extended metadata,
/// and writing the information to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Loads the image, reads the barcode, extracts metadata,
    /// and saves it to a file while handling possible errors.
    /// </summary>
    static void Main()
    {
        // Define input PNG path and output text file path based on the current directory
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "dotcode.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "dotcode_metadata.txt");

        // Verify that the input file exists before attempting to read it
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Initialize BarCodeReader for DotCode symbology
            using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.DotCode))
            {
                bool anyFound = false;

                // Iterate through detected barcodes (process only the first one)
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    anyFound = true;

                    // Prepare lines containing basic and extended DotCode properties
                    string[] lines =
                    {
                        $"CodeType:{result.CodeTypeName}",
                        $"CodeText:{result.CodeText}",
                        $"IsReaderInitialization:{result.Extended.DotCode.IsReaderInitialization}",
                        $"StructuredAppendModeBarcodesCount:{result.Extended.DotCode.StructuredAppendModeBarcodesCount}",
                        $"StructuredAppendModeBarcodeId:{result.Extended.DotCode.StructuredAppendModeBarcodeId}"
                    };

                    // Write the metadata to the output text file
                    File.WriteAllLines(outputPath, lines);
                    Console.WriteLine($"Metadata written to {outputPath}");
                    break; // Process only the first detected barcode
                }

                // Inform the user if no barcode was detected
                if (!anyFound)
                {
                    Console.WriteLine("No barcode detected in the image.");
                }
            }
        }
        // Handle specific Aspose.BarCode exceptions
        catch (BarCodeException ex)
        {
            Console.WriteLine($"Aspose.BarCode error: {ex.Message}");
        }
        // Handle any other unexpected exceptions
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}