// Title: Encode binary file to DataMatrix barcode using Aspose.BarCode
// Description: Demonstrates how to read a raw binary file, encode its contents into a DataMatrix barcode, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DataMatrix symbology with binary encoding. It showcases the use of BarcodeGenerator, EncodeTypes, DataMatrixEncodeMode, and image saving options—common tasks for developers who need to embed binary data in barcodes for inventory, tracking, or data‑matrix applications.
// Prompt: Use SetCodeText to encode raw binary file "binary2.bin" into a DataMatrix barcode, set DataMatrix.EncodeMode to Binary, save as PNG.
// Tags: datamatrix, binary encoding, barcode generation, png output, aspose.barcode, setcodetext

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DataMatrix barcode from a binary file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that reads a binary file, encodes it into a DataMatrix barcode, and saves the barcode as a PNG image.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths.
        const string inputFile = "binary2.bin";
        const string outputFile = "binary2.png";

        // Verify that the input binary file exists.
        if (!File.Exists(inputFile))
        {
            Console.WriteLine($"Input file not found: {inputFile}");
            return;
        }

        // Read the entire binary file into a byte array.
        byte[] data = File.ReadAllBytes(inputFile);

        // Initialize the barcode generator for DataMatrix symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Set the raw binary data as the code text.
            generator.SetCodeText(data);

            // Configure the DataMatrix encoder to use binary mode.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;

            // Save the generated barcode as a PNG image.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user that the barcode has been saved.
        Console.WriteLine($"DataMatrix barcode saved to {outputFile}");
    }
}