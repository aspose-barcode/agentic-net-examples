// Title: Generate Data Matrix barcode with automatic size and EMF output
// Description: Demonstrates creating a Data Matrix barcode, automatically selecting its size, setting the X‑dimension to 2 pixels, and saving the image as an EMF file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension and use the BarcodeGenerator class to produce vector‑format outputs. Typical use cases include generating high‑resolution barcodes for print media or Windows applications where EMF is required. Developers often need to adjust size, dimensions, and export formats using the Parameters.Barcode and BarCodeImageFormat APIs.
// Prompt: On Windows, generate a Data Matrix barcode with automatic size selection, set Parameters.Barcode.XDimension.Pixels to 2, and save as EMF.
// Tags: datamatrix, barcode generation, xdimension, emf, aspose.barcode, windows

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Data Matrix barcode with custom X‑dimension and saving it as EMF.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures dimensions, and saves the image.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output EMF file in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DataMatrix.emf");

        // Initialize the barcode generator for Data Matrix symbology with sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample"))
        {
            // Set the X dimension (module size) to 2 pixels; size selection remains automatic
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            try
            {
                // Save the generated barcode as an EMF image
                generator.Save(outputPath, BarCodeImageFormat.Emf);
                Console.WriteLine($"Data Matrix barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a friendly message if the EMF export fails due to licensing
                if (ex.Message.Contains("evaluation"))
                {
                    Console.WriteLine("EMF export requires a valid Aspose.BarCode license.");
                }
                else
                {
                    Console.WriteLine($"Error saving barcode: {ex.Message}");
                }
            }
        }
    }
}