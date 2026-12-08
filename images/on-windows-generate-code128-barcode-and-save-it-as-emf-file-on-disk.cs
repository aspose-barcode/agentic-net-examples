// Title: Generate a Code128 barcode and save as EMF
// Description: Demonstrates how to create a Code128 barcode using Aspose.BarCode and export it to an EMF vector image file on Windows.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.Code128 and BarCodeImageFormat.Emf. Developers often need to generate barcodes for printing or embedding in documents, and EMF provides a scalable vector format suitable for high‑resolution output. Typical use cases include label creation, inventory systems, and report generation where vector graphics are required.
// Prompt: On Windows, generate a Code128 barcode and save it as an EMF file on disk.
// Tags: code128, barcode, emf, generation, aspose.barcode, vector-image

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code128 barcode and saves it as an EMF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output EMF file in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Code128.emf");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            try
            {
                // Save the generated barcode to the specified path in EMF format.
                generator.Save(outputPath, BarCodeImageFormat.Emf);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Detect license evaluation errors specific to EMF export.
                if (ex.Message != null && ex.Message.IndexOf("evaluation", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    Console.WriteLine("EMF export requires a valid Aspose.BarCode license. Please apply a license before using this feature.");
                }
                else
                {
                    // Output any other errors that occurred during saving.
                    Console.WriteLine($"Error saving barcode: {ex.Message}");
                }
            }
        }
    }
}