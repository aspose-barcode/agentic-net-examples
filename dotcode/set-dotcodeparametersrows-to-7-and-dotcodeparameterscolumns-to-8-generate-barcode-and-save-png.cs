// Title: Generate DotCode barcode with custom matrix size and save as PNG
// Description: Demonstrates how to configure DotCode parameters (rows and columns), generate a barcode, and save it as a PNG image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical scenarios include creating custom-sized DotCode barcodes for product labeling, inventory tracking, or data encoding. Developers often need to adjust matrix dimensions to meet specific scanning requirements, and this snippet illustrates that process.
// Prompt: Set DotCodeParameters.Rows to 7 and DotCodeParameters.Columns to 8, generate barcode, and save PNG.
// Tags: dotcode, generation, png, barcodegenerator, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DotCode barcode with a 7x8 matrix and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and handles any errors.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode_7x8.png");

        try
        {
            // Initialize the BarcodeGenerator with DotCode symbology and the desired text.
            using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DotCode, "Aspose"))
            {
                // Configure the DotCode matrix size: 7 rows and 8 columns.
                gen.Parameters.Barcode.DotCode.Rows = 7;
                gen.Parameters.Barcode.DotCode.Columns = 8;

                // Save the generated barcode image as PNG to the specified path.
                gen.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode was saved successfully.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occurred during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}