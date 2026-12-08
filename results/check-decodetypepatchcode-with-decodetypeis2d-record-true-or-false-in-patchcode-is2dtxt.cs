// Title: Check if PatchCode decode type is 2D
// Description: Demonstrates how to determine whether the PatchCode decode type is considered a 2‑D symbology using Aspose.BarCode and writes the result to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the use of DecodeType utilities to query symbology characteristics. It highlights key API classes such as DecodeType and common tasks like evaluating 2‑D capabilities and persisting results, which developers frequently need when processing various barcode formats.
// Prompt: Check DecodeType.PatchCode with DecodeType.Is2D, record true or false in patchcode_is2d.txt.
// Tags: barcode, decode, patchcode, is2d, file-output, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that checks whether the PatchCode decode type is classified as a 2‑D barcode
/// and records the boolean result in a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Determines if DecodeType.PatchCode is 2‑D and writes the outcome to "patchcode_is2d.txt".
    /// </summary>
    static void Main()
    {
        try
        {
            // Obtain the DecodeType value for PatchCode.
            BaseDecodeType patchCodeDecodeType = DecodeType.PatchCode;

            // Use DecodeType.Is2D to check if the symbology is considered 2‑D.
            bool is2D = DecodeType.Is2D(patchCodeDecodeType);

            // Build the full path for the output text file in the current directory.
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "patchcode_is2d.txt");

            // Write the boolean result ("True" or "False") to the file.
            File.WriteAllText(outputPath, is2D.ToString());

            // Inform the user of the result via console output.
            Console.WriteLine($"PatchCode Is2D: {is2D}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}