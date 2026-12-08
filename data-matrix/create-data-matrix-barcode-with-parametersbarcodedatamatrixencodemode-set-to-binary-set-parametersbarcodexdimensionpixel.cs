// Title: Create Data Matrix barcode with binary encoding and custom X-dimension
// Description: Demonstrates generating a Data Matrix barcode using binary encode mode, setting the X‑dimension to 4 pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as EncodeMode and XDimension for Data Matrix symbology. It shows the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, which are commonly needed when developers need to produce high‑density 2‑D barcodes for inventory, tracking, or data‑matrix applications.
// Prompt: Create a Data Matrix barcode with Parameters.Barcode.DataMatrix.EncodeMode set to Binary, set Parameters.Barcode.XDimension.Pixels to 4, and save as PNG.
// Tags: datamatrix, binary encode, xdimension, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Data Matrix barcode with binary encoding and a custom X‑dimension, then saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures parameters, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrixBinary.png");

        // Sample binary data to encode in the barcode
        byte[] data = { 0xFF, 0xFE, 0xFD, 0xFC };

        // Initialize the barcode generator for Data Matrix symbology
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Set the code text using the binary data array
            generator.SetCodeText(data);

            // Configure the X-dimension (module size) to 4 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Set the Data Matrix encode mode to Binary for raw byte encoding
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Data Matrix barcode saved to: {outputPath}");
    }
}