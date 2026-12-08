// Title: Encode binary data into a DataMatrix barcode and save as PNG
// Description: Demonstrates encoding a byte array as binary data into a DataMatrix barcode using Aspose.BarCode, then saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on DataMatrix symbology. It showcases the use of BarcodeGenerator, setting code text from a byte array, configuring EncodeMode to Binary, and exporting the result as a PNG image. Developers working with 2D barcodes for compact data storage or inventory systems often need to encode raw binary payloads, and this pattern illustrates the typical API workflow.
// Prompt: Encode binary data from byte array {0xDE,0xAD,0xFA,0xCE} into DataMatrix using SetCodeText, set EncodeMode Binary, save as PNG.
// Tags: datamatrix, binary, encode, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a DataMatrix barcode from binary data and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "datamatrix_binary.png");

        // Prepare the binary data to be encoded.
        byte[] data = new byte[] { 0xDE, 0xAD, 0xFA, 0xCE };

        // Initialize the barcode generator for DataMatrix symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Set the binary data as the code text.
            generator.SetCodeText(data);

            // Configure the DataMatrix encoder to treat the input as binary.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}