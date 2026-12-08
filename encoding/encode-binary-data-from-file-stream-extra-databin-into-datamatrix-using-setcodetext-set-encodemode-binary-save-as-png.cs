// Title: Encode binary file to DataMatrix barcode and save as PNG
// Description: This example reads a binary file, encodes its contents into a DataMatrix barcode using Aspose.BarCode, and saves the barcode image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode generation for DataMatrix symbology, focusing on binary data encoding. It showcases the use of BarcodeGenerator, setting code text with raw bytes, configuring DataMatrixEncodeMode to Binary, and exporting the result as a PNG image. Ideal for developers needing to embed binary payloads in barcodes for inventory, tracking, or data‑matrix applications.
// Prompt: Encode binary data from file stream "extra_data.bin" into DataMatrix using SetCodeText, set EncodeMode Binary, save as PNG.
// Tags: datamatrix, binary, encode, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates encoding binary data from a file into a DataMatrix barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Reads binary data, generates a DataMatrix barcode, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths
        string inputPath = "extra_data.bin";
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "datamatrix.png");

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Read the entire binary file into a byte array
        byte[] binaryData = File.ReadAllBytes(inputPath);

        // Initialize the barcode generator for DataMatrix symbology
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Set the raw binary data as the barcode's code text
            generator.SetCodeText(binaryData);

            // Configure the DataMatrix encoder to treat the data as binary
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}