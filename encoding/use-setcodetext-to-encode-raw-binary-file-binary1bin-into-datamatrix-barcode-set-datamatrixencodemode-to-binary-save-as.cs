// Title: Encode binary file to DataMatrix barcode using Aspose.BarCode
// Description: Demonstrates how to read a raw binary file, set the DataMatrix encode mode to Binary, and generate a PNG barcode image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on creating DataMatrix barcodes from binary data. It showcases the use of BarcodeGenerator, EncodeTypes, DataMatrixEncodeMode, and image saving options. Developers working with inventory, tracking, or encoding binary payloads often need to generate DataMatrix symbols in PNG format for integration with scanning systems.
// Prompt: Use SetCodeText to encode raw binary file "binary1.bin" into a DataMatrix barcode, set DataMatrix.EncodeMode to Binary, save as PNG.
// Tags: datamatrix, binary, encode, png, aspose.barcodes, generation

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates encoding a binary file into a DataMatrix barcode and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// </summary>
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "binary1.bin";
        string outputPath = "datamatrix.png";

        // Verify that the input binary file exists
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Read the entire binary file into a byte array
        byte[] data = File.ReadAllBytes(inputPath);

        // Create a BarcodeGenerator for DataMatrix symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Set the barcode content using the raw binary data
            generator.SetCodeText(data);

            // Configure the DataMatrix encoder to treat the data as binary
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"DataMatrix barcode saved to {outputPath}");
    }
}