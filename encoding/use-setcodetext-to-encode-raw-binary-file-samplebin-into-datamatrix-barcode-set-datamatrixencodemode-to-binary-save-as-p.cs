// Title: Encode binary file to DataMatrix barcode and save as PNG
// Description: Demonstrates how to read a raw binary file, encode its contents into a DataMatrix barcode using Aspose.BarCode, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with DataMatrix symbology. It covers setting the barcode text from a byte array, configuring DataMatrix.EncodeMode to Binary, and exporting the barcode to common image formats. Developers working with inventory, tracking, or any application requiring binary data representation in barcodes can reference this pattern.
// Prompt: Use SetCodeText to encode raw binary file "sample.bin" into a DataMatrix barcode, set DataMatrix.EncodeMode to Binary, save as PNG.
// Tags: datamatrix, binary, encode, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates encoding a binary file into a DataMatrix barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Reads a binary file, generates a DataMatrix barcode, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths
        const string inputFile = "sample.bin";
        const string outputFile = "sample_datamatrix.png";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputFile))
        {
            Console.WriteLine($"Input file not found: {inputFile}");
            return;
        }

        // Read the entire binary file into a byte array
        byte[] data = File.ReadAllBytes(inputFile);

        // Initialize the barcode generator for DataMatrix symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Set the barcode text using the raw binary data
            generator.SetCodeText(data);

            // Configure the DataMatrix encoder to treat the data as binary
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;

            // Save the generated barcode as a PNG image
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Notify the user that the barcode image has been saved
        Console.WriteLine($"DataMatrix barcode saved to {outputFile}");
    }
}