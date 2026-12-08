// Title: Verify if MaxiCode decode type is 2D
// Description: Demonstrates checking whether DecodeType.MaxiCode is classified as a 2‑dimensional barcode type and writes the result to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition utilities, focusing on DecodeType classification. It shows how to use the static DecodeType.Is2D method to determine if a specific barcode symbology is 2D, a common need when handling different barcode formats in scanning applications. Developers often need to programmatically differentiate 1D and 2D symbologies to apply appropriate processing logic.
// Prompt: Verify DecodeType.MaxiCode using DecodeType.Is2D, and save verification result to maxicode_is2d.txt.
// Tags: barcode, decode type, is2d, maxicode, aspnet, file output, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates verification of DecodeType.MaxiCode as a 2D barcode type and writes the result to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Checks if DecodeType.MaxiCode is 2D and saves the result to maxicode_is2d.txt.
    /// </summary>
    static void Main()
    {
        // Determine whether the MaxiCode symbology is considered a 2‑dimensional type
        bool is2D = DecodeType.Is2D(DecodeType.MaxiCode);

        // Prepare the output string containing the verification result
        string output = $"DecodeType.MaxiCode Is2D: {is2D}";

        // Build the full path for the result file in the current working directory
        string filePath = Path.Combine(Directory.GetCurrentDirectory(), "maxicode_is2d.txt");

        // Write the verification result to the text file
        File.WriteAllText(filePath, output);
    }
}