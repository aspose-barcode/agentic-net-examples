// Title: Write Code128 barcode to EMF file using Aspose.BarCode
// Description: Demonstrates generating a Code128 barcode and saving it as an EMF image file on Windows.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, showing how to use the BarcodeGenerator class with EncodeTypes.Code128 to create barcodes and export them to vector formats such as EMF. Typical use cases include creating high‑resolution printable barcodes for Windows applications, reports, or documents. Developers often need to write the barcode directly to a FileStream for further processing or integration with other I/O workflows.
// Prompt: On Windows, write a Code128 barcode to a FileStream in EMF format and close the stream.
// Tags: code128, barcode, emf, filestream, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode and saves it as an EMF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, writes it to a FileStream in EMF format, and handles licensing issues.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "code128.emf");

        // Create a FileStream for writing the EMF image.
        using (FileStream stream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Initialize the barcode generator with Code128 symbology and the desired data.
            BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678");

            try
            {
                // Save the generated barcode directly to the FileStream in EMF format.
                generator.Save(stream, BarCodeImageFormat.Emf);
            }
            catch (Exception ex)
            {
                // Detect evaluation license limitation for EMF export and inform the user.
                if (ex.Message.Contains("evaluation"))
                {
                    Console.WriteLine("EMF export requires a valid Aspose.BarCode license.");
                    return;
                }

                // Re‑throw any other unexpected exceptions.
                throw;
            }
        }
    }
}