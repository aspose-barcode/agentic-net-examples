// Title: Generate and Read HIBC Complex Barcode with Resource Cleanup
// Description: Demonstrates creating a HIBC Code128LIC complex barcode, saving it as PNG, then reading it back while ensuring proper disposal of generator and reader objects.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, focusing on complex barcode handling. It showcases the use of ComplexBarcodeGenerator for creating HIBC complex barcodes and BarCodeReader for decoding them. Developers working with healthcare or logistics barcodes often need to generate, store, and later read such barcodes, making proper resource management essential.
// Prompt: Dispose of BarCodeReader and ComplexBarcodeGenerator objects in a finally block to ensure resource cleanup.
// Tags: hibc, complex barcode, generation, recognition, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that generates a HIBC complex barcode, saves it to a temporary PNG file,
/// reads it back, and cleans up resources.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates, reads, and deletes a temporary barcode image while disposing
    /// generator and reader objects in finally blocks.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary file path for the generated barcode image
        string tempPath = Path.Combine(Path.GetTempPath(), "hibc_complex.png");

        // Create HIBCLIC primary data codetext
        var complexCodetext = new HIBCLICPrimaryDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCCode128LIC,
            Data = new PrimaryData
            {
                ProductOrCatalogNumber = "12345",
                LabelerIdentificationCode = "A999",
                UnitOfMeasureID = 1
            }
        };

        // Generate the barcode and save to file, disposing the generator in finally
        ComplexBarcodeGenerator generator = null;
        try
        {
            generator = new ComplexBarcodeGenerator(complexCodetext);
            generator.Save(tempPath, BarCodeImageFormat.Png);
            Console.WriteLine($"Barcode image saved to: {tempPath}");
        }
        finally
        {
            // Ensure the generator releases any unmanaged resources
            generator?.Dispose();
        }

        // Read the barcode from the saved image, disposing the reader in finally
        BarCodeReader reader = null;
        try
        {
            reader = new BarCodeReader(tempPath, DecodeType.HIBCCode128LIC);
            foreach (var result in reader.ReadBarCodes())
            {
                Console.WriteLine($"Decoded CodeText: {result.CodeText}");
                Console.WriteLine($"Code Type Name: {result.CodeTypeName}");
            }
        }
        finally
        {
            // Ensure the reader releases any unmanaged resources
            reader?.Dispose();
        }

        // Clean up the temporary image file
        if (File.Exists(tempPath))
        {
            try
            {
                File.Delete(tempPath);
                Console.WriteLine("Temporary barcode image deleted.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to delete temporary file: {ex.Message}");
            }
        }
    }
}