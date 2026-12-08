// Title: Encode binary file to DataMatrix barcode and save as PNG
// Description: This example reads binary data from a file, encodes it into a DataMatrix barcode using Aspose.BarCode, and saves the barcode image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode generation for DataMatrix symbology with binary encoding. It showcases the use of BarcodeGenerator, setting EncodeTypes.DataMatrix, configuring DataMatrix.EncodeMode, and saving the result in a common image format. Developers working with inventory, tracking, or any scenario requiring compact binary data representation in barcodes will find this pattern useful.
// Prompt: Encode binary data from file stream "data.bin" into a DataMatrix barcode using SetCodeText, set DataMatrix.EncodeMode to Binary, save as PNG.
// Tags: datamatrix, binary, encode, png, aspose.barcode, generation, barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to read binary data from a file and generate a DataMatrix barcode image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Reads "data.bin", creates a DataMatrix barcode with binary encoding,
    /// and writes the result to "datamatrix.png".
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "data.bin";
        string outputPath = "datamatrix.png";

        // Verify that the input file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Read the entire file into a byte array.
        byte[] data;
        using (FileStream fs = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            data = new byte[fs.Length];
            int bytesRead = fs.Read(data, 0, data.Length);
            // Ensure the whole file was read successfully.
            if (bytesRead != data.Length)
            {
                Console.WriteLine("Failed to read the complete file.");
                return;
            }
        }

        // Create a barcode generator for DataMatrix symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Set the binary data as the code text.
            generator.SetCodeText(data);
            // Configure the DataMatrix encoder to treat the data as binary.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;
            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"DataMatrix barcode saved to {outputPath}");
    }
}