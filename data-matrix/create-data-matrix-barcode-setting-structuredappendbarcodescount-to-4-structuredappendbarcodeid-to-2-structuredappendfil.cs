// Title: Generate Data Matrix barcode with Structured Append settings
// Description: Demonstrates creating a Data Matrix barcode, configuring Structured Append properties, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on Data Matrix symbology and advanced Structured Append features. It showcases the use of BarcodeGenerator, EncodeTypes, and the DataMatrix parameters to control multi-part barcode creation, a common requirement for packaging and document encoding scenarios. Developers looking for guidance on configuring Structured Append for Data Matrix can reference this snippet.
// Prompt: Create a Data Matrix barcode setting StructuredAppendBarcodesCount to 4, StructuredAppendBarcodeId to 2, StructuredAppendFileId to 100, and save as PNG.
// Tags: data matrix, structured append, png, barcodegenerator, parameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Data Matrix barcode with Structured Append configuration and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, applies Structured Append settings, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrixStructuredAppend.png");

        // Initialize the barcode generator for Data Matrix symbology with sample text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample"))
        {
            // Set Structured Append properties: total count, current part ID, and file identifier.
            gen.Parameters.Barcode.DataMatrix.StructuredAppendBarcodesCount = 4;
            gen.Parameters.Barcode.DataMatrix.StructuredAppendBarcodeId = 2;
            gen.Parameters.Barcode.DataMatrix.StructuredAppendFileId = 100;

            // Save the generated barcode as a PNG image to the specified path.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Data Matrix barcode saved to: {outputPath}");
    }
}