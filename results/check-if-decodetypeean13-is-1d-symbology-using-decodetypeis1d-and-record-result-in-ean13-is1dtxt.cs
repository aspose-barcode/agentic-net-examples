// Title: Check if EAN13 barcode symbology is 1D
// Description: Demonstrates using Aspose.BarCode's DecodeType.Is1D method to determine whether the EAN13 symbology is classified as a 1‑dimensional barcode and writes the result to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to query symbology characteristics with the DecodeType class. Typical use cases include validating supported barcode types, conditional processing based on 1D/2D classification, and generating reports. Developers often need to programmatically inspect symbology properties using Is1D, Is2D, or related helpers.
// Prompt: Check if DecodeType.EAN13 is a 1D symbology using DecodeType.Is1D, and record result in ean13_is1d.txt.
// Tags: barcode symbology, 1d detection, decode type, aspose.barcode, file output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Entry point for the example that checks whether the EAN13 symbology is 1D and writes the result to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Determines if DecodeType.EAN13 is a 1‑dimensional barcode, saves the boolean result to "ean13_is1d.txt",
    /// and prints the outcome to the console.
    /// </summary>
    static void Main()
    {
        // Use Aspose.BarCode's helper to check if the EAN13 symbology is 1D
        bool is1D = DecodeType.Is1D(DecodeType.EAN13);

        // Build the full path for the output text file in the current working directory
        string filePath = Path.Combine(Directory.GetCurrentDirectory(), "ean13_is1d.txt");

        // Write the boolean result ("True" or "False") to the file
        File.WriteAllText(filePath, is1D.ToString());

        // Output the result to the console for immediate feedback
        Console.WriteLine($"DecodeType.EAN13 Is1D: {is1D}");
    }
}