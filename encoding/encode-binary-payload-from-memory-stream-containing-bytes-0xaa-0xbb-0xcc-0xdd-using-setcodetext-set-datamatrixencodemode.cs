// Title: Encode binary data into a DataMatrix barcode and save as PNG
// Description: Demonstrates how to encode a binary payload from a memory stream into a DataMatrix barcode using Aspose.BarCode, setting the encode mode to Binary, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to work with the BarcodeGenerator class to create DataMatrix symbols. It covers typical scenarios such as encoding raw binary data for inventory tracking, product labeling, or data storage, where developers need to set DataMatrix.EncodeMode to Binary and customize image output. The snippet showcases key API classes like BarcodeGenerator, EncodeTypes, DataMatrixEncodeMode, and BarCodeImageFormat, providing a reusable pattern for similar barcode creation tasks.
// Prompt: Encode binary payload from memory stream containing bytes 0xAA,0xBB,0xCC,0xDD using SetCodeText, set DataMatrix.EncodeMode to Binary, save as PNG.
// Tags: datamatrix, binary, png, aspose.barcodes, generation

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a DataMatrix barcode from a binary payload and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a memory stream with binary data,
    /// configures the barcode generator for binary encoding, and writes the PNG image to disk.
    /// </summary>
    static void Main()
    {
        // Prepare binary payload in a memory stream
        byte[] payload = new byte[] { 0xAA, 0xBB, 0xCC, 0xDD };
        using (var memoryStream = new MemoryStream())
        {
            // Write the payload bytes to the stream
            memoryStream.Write(payload, 0, payload.Length);
            // Reset position to the beginning for reading
            memoryStream.Position = 0;

            // Read bytes back from the stream into a buffer
            byte[] data = new byte[memoryStream.Length];
            memoryStream.Read(data, 0, data.Length);

            // Generate DataMatrix barcode with binary encoding
            using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
            {
                // Set the binary data as the code text
                generator.SetCodeText(data);
                // Configure the DataMatrix encoder to treat the data as binary
                generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;

                // Optional: set module size for better visibility
                generator.Parameters.Barcode.XDimension.Pixels = 4;

                // Determine output file path in the current directory
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "datamatrix_binary.png");
                // Save the generated barcode as a PNG image
                generator.Save(outputPath, BarCodeImageFormat.Png);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
        }
    }
}