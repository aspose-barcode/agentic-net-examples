// Title: Create Data Matrix barcode with Structured Append and save as JPEG
// Description: Generates a Data Matrix barcode, configures Structured Append parameters, and saves the result as a JPEG image file.
// Category-Description: This example demonstrates Aspose.BarCode barcode generation focusing on Structured Append for Data Matrix symbology. It uses the BarcodeGenerator class with EncodeTypes.DataMatrix and BarCodeImageFormat to produce images, a common scenario when splitting large data across multiple barcodes for printing or scanning applications. Developers often refer to such samples to learn how to set Structured Append properties and export barcodes in various formats.
// Prompt: Create a Data Matrix barcode setting StructuredAppendBarcodesCount to 8, StructuredAppendBarcodeId to 5, StructuredAppendFileId to 5000, and save as JPEG.
// Tags: data matrix, structured append, barcode generation, jpeg, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Data Matrix barcode with Structured Append settings and saving it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures Structured Append, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output JPEG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrixStructuredAppend.jpg");

        // Initialize the barcode generator for Data Matrix symbology with the sample text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample"))
        {
            // Set Structured Append properties: total count, barcode ID, and file ID.
            generator.Parameters.Barcode.DataMatrix.StructuredAppendBarcodesCount = 8;
            generator.Parameters.Barcode.DataMatrix.StructuredAppendBarcodeId = 5;
            generator.Parameters.Barcode.DataMatrix.StructuredAppendFileId = 5000;

            // Save the generated barcode as a JPEG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Data Matrix barcode saved to: {outputPath}");
    }
}