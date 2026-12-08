// Title: Create Data Matrix barcode and export to EMF on Windows
// Description: Demonstrates generating a Data Matrix barcode with automatic encoding mode and UTF-8 ECI, then saving it as an EMF vector image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on Data Matrix symbology. It shows how to configure Data Matrix specific parameters such as EncodeMode and ECIEncoding using the BarcodeGenerator class, and how to export the result to a Windows-compatible EMF format. Developers working with high-density 2-D barcodes and needing scalable vector output can use this pattern for printing, reporting, or further image processing.
// Prompt: On Windows, create a Data Matrix barcode with Parameters.Barcode.DataMatrix.EncodeMode set to Auto, set Parameters.Barcode.DataMatrix.ECIEncoding to ECIEncodings.UTF8, and save as EMF.
// Tags: datamatrix, barcode, generation, emf, encode-mode, eci-encoding, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates creating a Data Matrix barcode with automatic encoding and UTF‑8 ECI, then saving it as an EMF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates the barcode and handles saving errors.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output EMF file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DataMatrix.emf");

        // Initialize the barcode generator for Data Matrix symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample Text"))
        {
            // Set the Data Matrix encoding mode to automatic selection.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Auto;

            // Specify UTF‑8 as the ECI (Extended Channel Interpretation) encoding.
            generator.Parameters.Barcode.DataMatrix.ECIEncoding = ECIEncodings.UTF8;

            try
            {
                // Save the generated barcode as an EMF vector image.
                generator.Save(outputPath, BarCodeImageFormat.Emf);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Detect license-related errors specific to EMF export.
                if (ex.Message.Contains("evaluation", StringComparison.OrdinalIgnoreCase))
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