// Title: Generate Postnet barcode and save as EMF on Windows
// Description: Demonstrates creating a Postnet barcode with a 4‑pixel X‑dimension and exporting it to an EMF file using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension and save the result in vector formats like EMF. It uses the BarcodeGenerator class with EncodeTypes.Postnet, a common scenario for mailing applications that require Postnet symbology. Developers often need to generate high‑resolution barcodes for printing or embedding in Windows graphics, and this snippet shows the typical workflow.
// Prompt: On Windows, generate a Postnet barcode with XDimension 4 pixels and save as EMF.
// Tags: postnet, barcode, generation, xdimension, emf, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Postnet barcode with a 4‑pixel X‑dimension and saving it as an EMF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its dimensions, and writes the EMF output.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file path in the system temporary folder
        string outputPath = Path.Combine(Path.GetTempPath(), "PostnetBarcode.emf");

        // Initialize the barcode generator with Postnet symbology and the data to encode
        using (var generator = new BarcodeGenerator(EncodeTypes.Postnet, "123456"))
        {
            // Set the X‑dimension (module width) to 4 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            try
            {
                // Save the generated barcode as an EMF vector image
                generator.Save(outputPath, BarCodeImageFormat.Emf);
                Console.WriteLine($"Barcode saved to: {outputPath}");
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
                    Console.WriteLine($"Error generating barcode: {ex.Message}");
                }
            }
        }
    }
}