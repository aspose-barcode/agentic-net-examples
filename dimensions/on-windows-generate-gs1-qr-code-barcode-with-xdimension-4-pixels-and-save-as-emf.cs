// Title: Generate GS1 QR Code barcode and save as EMF
// Description: Demonstrates creating a GS1 QR Code with a 4‑pixel X‑dimension and exporting it to an EMF file on Windows.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to configure barcode parameters (such as XDimension) and export to vector formats. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, which are commonly employed for creating high‑quality barcodes for print and desktop applications.
// Prompt: On Windows, generate a GS1 QR Code barcode with XDimension 4 pixels and save as EMF.
// Tags: gs1qr, qr code, xdimension, emf, aspose.barcode, barcode generation, windows

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a GS1 QR Code barcode with a specific X-dimension
/// and saves it as an EMF vector image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Build the full path for the output EMF file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1qr.emf");

        // Initialize the barcode generator for GS1 QR Code with the sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1QR, "(01)12345678901231"))
        {
            // Set the X-dimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            try
            {
                // Save the generated barcode as an EMF file.
                generator.Save(outputPath, BarCodeImageFormat.Emf);
                Console.WriteLine($"Barcode saved to {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a friendly message if the evaluation version blocks EMF export.
                if (ex.Message.Contains("evaluation"))
                {
                    Console.WriteLine("EMF export requires a valid Aspose.BarCode license.");
                }
                else
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}