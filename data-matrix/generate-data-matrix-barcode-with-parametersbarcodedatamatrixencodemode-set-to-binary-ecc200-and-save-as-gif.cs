// Title: Generate Data Matrix barcode with binary encoding and ECC200 saved as GIF
// Description: Demonstrates creating a Data Matrix barcode using binary encode mode and ECC200 error correction, then saving it as a GIF image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure Data Matrix specific parameters such as EncodeMode and EccType. It shows typical usage of the BarcodeGenerator class and its Parameters property for setting symbology options, a common task for developers needing high‑density 2‑D barcodes with binary data and robust error correction.
// Prompt: Generate a Data Matrix barcode with Parameters.Barcode.DataMatrix.EncodeMode set to Binary, ECC200, and save as GIF.
// Tags: data matrix, binary encode, ecc200, gif, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Data Matrix barcode with binary encoding and ECC200 error correction, saved as a GIF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures encoding options, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "datamatrix_binary_ecc200.gif");

        // Sample binary data to encode in the barcode.
        byte[] data = { 0xFF, 0xFE, 0xFD, 0xFC, 0xFB, 0xFA, 0xF9 };

        // Initialize the Data Matrix barcode generator.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Assign the binary data as the code text.
            generator.SetCodeText(data);

            // Configure the Data Matrix specific parameters.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary; // Use binary encoding mode.
            generator.Parameters.Barcode.DataMatrix.EccType = DataMatrixEccType.Ecc200;       // Set error correction to ECC200.

            // Save the generated barcode as a GIF image.
            generator.Save(outputPath, BarCodeImageFormat.Gif);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Data Matrix barcode saved to: {outputPath}");
    }
}