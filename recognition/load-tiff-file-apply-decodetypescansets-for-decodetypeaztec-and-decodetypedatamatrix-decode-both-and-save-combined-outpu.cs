// Title: Decode Aztec and DataMatrix barcodes from a TIFF file
// Description: Demonstrates loading a multi-page TIFF, decoding Aztec and DataMatrix symbols, and writing the combined results to a text file.
// Category-Description: This example belongs to the barcode recognition category of Aspose.BarCode for .NET, illustrating how to use BarCodeReader with multiple DecodeType values to extract different symbologies from image files. Typical use cases include batch processing of scanned documents or multi-page images where several barcode types may be present. Developers often need to combine results into a single output for reporting or further processing.
// Prompt: Load a TIFF file, apply DecodeType.ScanSets for DecodeType.Aztec and DecodeType.DataMatrix, decode both, and save combined output to aztec_datamatrix.txt.
// Tags: aztec, datamatrix, barcode, decode, tiff, textfile, aspose.barcode, barcodereader

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads Aztec and DataMatrix barcodes from a TIFF file
/// and saves the combined decoded text to a .txt file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the path to the input TIFF file.
        string tiffPath = "input.tif";

        // Verify that the input file exists before proceeding.
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine($"File not found: {tiffPath}");
            return;
        }

        // StringBuilder to accumulate decoded barcode results.
        var sb = new StringBuilder();

        // Initialize BarCodeReader for Aztec and DataMatrix symbologies.
        using (var reader = new BarCodeReader(tiffPath, DecodeType.Aztec, DecodeType.DataMatrix))
        {
            // Read all barcodes from the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Append each decoded result to the StringBuilder.
            foreach (var result in results)
            {
                sb.AppendLine($"{result.CodeTypeName}:{result.CodeText}");
            }
        }

        // Define the output text file path.
        string outputPath = "aztec_datamatrix.txt";

        // Write the combined results to the output file.
        File.WriteAllText(outputPath, sb.ToString());

        // Inform the user that the operation completed successfully.
        Console.WriteLine($"Decoded results saved to {outputPath}");
    }
}