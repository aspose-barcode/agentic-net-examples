// Title: Generate Data Matrix barcode with reader programming flag and save as EMF
// Description: Demonstrates how to create a Data Matrix barcode with ECC200 error correction, enable the reader programming mode, and export it to an EMF file on Windows.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical scenarios include creating machine‑readable symbols for inventory, packaging, or authentication where specific encoding options like ECC200 and reader programming are required. Developers often need to customize barcode parameters and export to vector formats such as EMF for high‑quality printing.
// Prompt: On Windows, generate a Data Matrix barcode with Parameters.Barcode.DataMatrix.IsReaderProgramming set to true, ECC200, and save as EMF.
// Tags: data matrix, barcode generation, emf, reader programming, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Data Matrix barcode with reader programming enabled
/// and saves it as an EMF file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // -----------------------------------------------------------------
        // Prepare a unique temporary output directory and file path.
        // -----------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "DataMatrixEMF_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "DataMatrixReaderProgramming.emf");

        // -----------------------------------------------------------------
        // Create a BarcodeGenerator for Data Matrix with sample data.
        // -----------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SampleData"))
        {
            // Set the error correction level to ECC200.
            generator.Parameters.Barcode.DataMatrix.EccType = DataMatrixEccType.Ecc200;

            // Enable the reader programming flag (required for certain scanners).
            generator.Parameters.Barcode.DataMatrix.IsReaderProgramming = true;

            // -----------------------------------------------------------------
            // Attempt to save the barcode as an EMF file.
            // EMF export requires a valid Aspose.BarCode license; handle evaluation mode gracefully.
            // -----------------------------------------------------------------
            try
            {
                generator.Save(outputPath, BarCodeImageFormat.Emf);
                Console.WriteLine("Barcode saved to: " + outputPath);
            }
            catch (Exception ex)
            {
                // Detect evaluation license limitation and inform the user.
                if (ex.Message != null && ex.Message.IndexOf("evaluation", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    Console.WriteLine("EMF export requires a valid Aspose.BarCode license.");
                }
                else
                {
                    Console.WriteLine("Error saving barcode: " + ex.Message);
                }
            }
        }
    }
}