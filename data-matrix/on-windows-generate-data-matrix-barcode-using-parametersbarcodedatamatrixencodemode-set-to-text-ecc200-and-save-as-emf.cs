// Title: Generate Data Matrix barcode (Text mode, ECC200) and save as EMF
// Description: Demonstrates how to create a Data Matrix barcode with Text encode mode and ECC200 error correction using Aspose.BarCode, then export it to an EMF file on Windows.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on Data Matrix symbology configuration. It shows usage of the BarcodeGenerator class, setting DataMatrixEncodeMode and DataMatrixEccType properties, and saving the result with BarCodeImageFormat.Emf. Developers often need to generate high‑resolution vector images for printing or further processing, and this snippet illustrates the typical steps required.
// Prompt: On Windows, generate a Data Matrix barcode using Parameters.Barcode.DataMatrix.EncodeMode set to Text, ECC200, and save as EMF.
// Tags: datamatrix, barcode, generation, emf, encode-mode, ecc200, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Data Matrix barcode in Text encode mode with ECC200 error correction
/// and saving it as an EMF file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output EMF file
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DataMatrixTextEcc200.emf");

        // Initialize the barcode generator for Data Matrix symbology with sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample Text"))
        {
            // Set the Data Matrix encode mode to Text
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Text;

            // Set the error correction level to ECC200
            generator.Parameters.Barcode.DataMatrix.EccType = DataMatrixEccType.Ecc200;

            try
            {
                // Save the generated barcode as an EMF file
                generator.Save(outputPath, BarCodeImageFormat.Emf);
                Console.WriteLine($"Barcode saved to {outputPath}");
            }
            catch (Exception ex)
            {
                // Handle licensing issues specific to EMF export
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