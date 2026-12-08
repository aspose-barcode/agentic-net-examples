// Title: Extract barcode raw bytes from an image and save to binary files
// Description: This example reads a PNG image, detects all barcodes, extracts their raw CodeBytes arrays, and writes each array to a separate .bin file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition and raw data extraction. It uses BarCodeReader and BarCodeResult classes to locate barcodes, retrieve the CodeBytes property, and persist the binary data. Typical use cases include low‑level processing of barcode payloads, custom decoding, or archival of raw barcode information. Developers working with barcode scanning often need to access the raw byte representation for further analysis or integration with other systems.
// Prompt: Read a supplied PNG and save each recognized CodeBytes array to a separate local binary file.
// Tags: barcode, recognition, codebytes, binary output, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a PNG image, recognizing barcodes, and saving each barcode's raw byte data to separate binary files.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional image path argument, processes the image, and writes barcode byte arrays to temporary files.
    /// </summary>
    /// <param name="args">Command‑line arguments; the first argument can specify the input PNG file path.</param>
    static void Main(string[] args)
    {
        // Determine input file path: use first argument if provided, otherwise default to "sample.png"
        string inputPath = args.Length > 0 ? args[0] : "sample.png";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Create a unique temporary directory to store the output .bin files
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeBytes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        try
        {
            // Initialize the barcode reader for the supplied image
            using (BarCodeReader reader = new BarCodeReader(inputPath))
            {
                int index = 0; // Counter for naming output files

                // Iterate over each recognized barcode result
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Skip results that do not contain raw byte data
                    if (result.CodeBytes == null || result.CodeBytes.Length == 0)
                    {
                        Console.WriteLine($"Result {index} contains no CodeBytes.");
                        index++;
                        continue;
                    }

                    // Build the output file path and write the raw bytes
                    string outFile = Path.Combine(outputDir, $"barcode_{index}.bin");
                    File.WriteAllBytes(outFile, result.CodeBytes);
                    Console.WriteLine($"Saved CodeBytes to {outFile}");
                    index++;
                }

                // Inform the user if no barcodes were detected at all
                if (index == 0)
                {
                    Console.WriteLine("No barcodes were recognized in the image.");
                }
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during barcode reading or file operations
            Console.WriteLine($"Error during barcode reading: {ex.Message}");
        }
    }
}