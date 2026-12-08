// Title: Generate a MaxiCode barcode with UTF-8 encoding and save as EMF
// Description: Demonstrates creating a MaxiCode barcode containing Unicode characters using UTF-8 ECI encoding, then exporting it to an EMF vector image on Windows.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to configure ECI encoding for Unicode data and export barcodes to vector formats such as EMF. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, which are commonly needed when integrating barcode creation into Windows desktop or server applications that require high‑resolution scalable output.
// Prompt: On Windows, create a MaxiCode barcode using UTF-8 encoding and save as EMF.
// Tags: maxicode, utf-8, emf, barcode generation, aspose.barcode, eci encoding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a MaxiCode barcode with UTF-8 encoding and saving it as an EMF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and handles saving errors.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output EMF file in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "MaxiCode_UTF8.emf");

        // Text to encode; includes Unicode characters to demonstrate UTF-8 ECI support.
        string codeText = "犬Right狗";

        // Initialize the barcode generator for MaxiCode symbology with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codeText))
        {
            // Configure the generator to use UTF-8 ECI encoding for proper Unicode handling.
            generator.Parameters.Barcode.MaxiCode.ECIEncoding = ECIEncodings.UTF8;

            try
            {
                // Save the generated barcode as an EMF vector image.
                generator.Save(outputPath, BarCodeImageFormat.Emf);
                Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Detect license evaluation errors specific to EMF export.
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