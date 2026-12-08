// Title: Decode 2D barcode from PNG and save text to file
// Description: Demonstrates reading a PNG image containing a 2D barcode using Aspose.BarCode, extracting the decoded text, and writing it to a local text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the use of BarCodeReader with DecodeType.Types2D and ProcessorSettings for multi‑core processing. Typical scenarios include batch decoding of QR codes or DataMatrix images in automated workflows. Developers often need to configure processor settings, handle multiple results, and persist decoded data.
// Prompt: Read a supplied PNG using DecodeType.Types2D and BarCodeReader.ProcessorSettings (UseAllCores=true); save decoded text to a local file.
// Tags: barcode, 2d, decode, file, aspose.barcode, barcodereader, processorsettings

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a PNG image, decodes any 2D barcodes it contains,
/// and writes the decoded text values to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input image and output text file paths.
        string inputPath = "input.png";
        string outputPath = "decoded.txt";

        // Verify that the input file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Enable multi‑core processing for faster barcode recognition.
        BarCodeReader.ProcessorSettings.UseAllCores = true;

        // Initialize the barcode reader for 2D barcode types.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.Types2D))
        {
            // Perform the decoding operation.
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were found, inform the user and exit.
            if (results.Length == 0)
            {
                Console.WriteLine("No barcodes detected.");
                return;
            }

            // Collect decoded texts for later file output.
            string[] lines = new string[results.Length];
            for (int i = 0; i < results.Length; i++)
            {
                lines[i] = results[i].CodeText;
                Console.WriteLine($"{results[i].CodeTypeName}: {results[i].CodeText}");
            }

            // Attempt to write the decoded texts to the output file.
            try
            {
                File.WriteAllLines(outputPath, lines);
                Console.WriteLine($"Decoded texts saved to {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write output file: {ex.Message}");
            }
        }
    }
}