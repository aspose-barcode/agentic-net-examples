// Title: Create Data Matrix barcode with structured append and save as BMP
// Description: Generates a Data Matrix barcode using Aspose.BarCode, configures the encode mode to Text and structured append parameters, then saves the result as a BMP image file.
// Category-Description: This example demonstrates barcode generation with Aspose.BarCode, focusing on Data Matrix symbology and advanced features such as Structured Append. It uses the BarcodeGenerator class together with EncodeTypes, BarCodeImageFormat, and the Parameters property to customize encoding settings. Developers commonly use these APIs to create machine‑readable codes for inventory, tracking, and document automation scenarios.
// Prompt: Create a Data Matrix barcode with Parameters.Barcode.DataMatrix.EncodeMode set to Text, set StructuredAppendBarcodesCount to 3, StructuredAppendBarcodeId to 1 and StructuredAppendFileId to 100, and save as BMP.
// Tags: data matrix, structured append, bmp, barcode generation, aspose.barcode, encode mode, text encoding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a Data Matrix barcode with structured append settings and saving it as a BMP file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, applies settings, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output BMP file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrix.bmp");

        // Initialize the barcode generator for Data Matrix symbology with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample"))
        {
            // Set the Data Matrix encode mode to Text.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Text;

            // Configure Structured Append parameters: total count, current ID, and file ID.
            generator.Parameters.Barcode.DataMatrix.StructuredAppendBarcodesCount = 3;
            generator.Parameters.Barcode.DataMatrix.StructuredAppendBarcodeId = 1;
            generator.Parameters.Barcode.DataMatrix.StructuredAppendFileId = 100;

            // Save the generated barcode as a BMP image.
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Data Matrix barcode saved to: {outputPath}");
    }
}