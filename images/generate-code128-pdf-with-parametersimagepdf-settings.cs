// Title: Generate Code128 Barcode PDF using Aspose.BarCode
// Description: Creates a Code128 barcode and saves it as a PDF file using the Aspose.BarCode library.
// Category-Description: This example demonstrates barcode generation with Aspose.BarCode, focusing on creating a Code128 symbology and exporting it to a PDF document. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes—common tools for developers needing to embed barcodes in printable PDFs or reports. Typical scenarios include inventory labeling, shipping documents, and product packaging where PDF output is required.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: .
// Tags: code128, barcode generation, pdf output, aspose.barcode, barcodegenerator, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to generate a Code128 barcode and save it as a PDF file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the PDF to a temporary location.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "Code128.pdf");

        try
        {
            // Initialize the barcode generator with Code128 symbology and the desired data.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
            {
                // Placeholder for PDF-specific parameters if needed.
                // generator.Parameters.Image.Pdf.SomeProperty = ...; // No known properties, placeholder

                // Save the generated barcode as a PDF document.
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode PDF saved to: {outputPath}");
            }
        }
        // Handle errors specific to Aspose.BarCode operations.
        catch (BarCodeException ex)
        {
            Console.WriteLine("Failed to save Code128 barcode as PDF in evaluation mode.");
            Console.WriteLine($"Error: {ex.Message}");
        }
        // Handle any other unexpected exceptions.
        catch (Exception ex)
        {
            Console.WriteLine("An unexpected error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}