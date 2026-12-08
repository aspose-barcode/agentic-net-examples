// Title: Create MaxiCode barcode and export to EMF on Windows
// Description: Demonstrates generating a MaxiCode barcode with the value "MAXI123" and saving it as an EMF vector image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on creating two‑dimensional symbologies and exporting them to vector formats. It showcases the BarcodeGenerator class with EncodeTypes.MaxiCode and the BarCodeImageFormat.Emf output option, a common requirement for high‑resolution printing and Windows‑based applications. Developers often need to generate MaxiCode for logistics and export to EMF for scalable graphics.
// Prompt: On Windows, create a MaxiCode barcode with text "MAXI123" and save as EMF.
// Tags: maxicode, barcode generation, emf, aspose.barcode, encode types, vector export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a MaxiCode barcode and saving it as an EMF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and handles saving errors.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "MaxiCode.emf");

        // Initialize the barcode generator with MaxiCode symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "MAXI123"))
        {
            // Set the X-dimension (module size) in pixels for better visual quality.
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            try
            {
                // Save the generated barcode as an EMF vector image.
                generator.Save(outputPath, BarCodeImageFormat.Emf);
                Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a friendly message if the EMF export fails due to licensing.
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