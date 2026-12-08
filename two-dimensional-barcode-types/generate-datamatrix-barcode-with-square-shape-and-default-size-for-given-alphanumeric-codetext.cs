// Title: Generate a square DataMatrix barcode with default size
// Description: Demonstrates how to create a DataMatrix barcode using Aspose.BarCode with a square shape and default dimensions for an alphanumeric string.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DataMatrix symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce image files. Developers often need to generate DataMatrix codes for inventory, tracking, or labeling, and this snippet provides a quick start for creating default-sized square DataMatrix barcodes.
// Prompt: Generate a DataMatrix barcode with square shape and default size for given alphanumeric CodeText.
// Tags: datamatrix, barcode, generation, image, png, aspose.barcode, encode-types, default-size

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a square DataMatrix barcode with default size using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the text to encode in the barcode.
        string codeText = "ASPOSE123";

        // Define the output file path for the generated PNG image.
        string outputPath = "datamatrix.png";

        try
        {
            // Initialize the barcode generator with DataMatrix symbology and the specified code text.
            using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, codeText))
            {
                // Default parameters generate a square DataMatrix with appropriate size.
                // Save the generated barcode image to the specified path in PNG format.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode was successfully saved.
            Console.WriteLine($"DataMatrix barcode saved to {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}