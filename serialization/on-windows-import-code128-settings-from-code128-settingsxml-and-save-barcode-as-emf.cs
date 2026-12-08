// Title: Import Code128 barcode settings from XML and export as EMF
// Description: Demonstrates loading barcode generation settings from an XML file and saving the resulting Code128 barcode as an EMF vector image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showing how to import barcode configuration using BarcodeGenerator.ImportFromXml, generate a barcode, and export it to a vector format (EMF). Typical use cases include batch processing of barcode specifications stored in XML and creating high‑resolution printable graphics. Developers often need to work with BarcodeGenerator, BarCodeImageFormat, and file I/O when automating barcode creation pipelines.
// Prompt: On Windows, import Code128 settings from "code128_settings.xml" and save the barcode as EMF.
// Tags: code128, import, xml, emf, vector, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates importing Code128 barcode settings from an XML file and saving the barcode as an EMF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads settings, generates the barcode, and saves it as EMF.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the input XML settings file and the output EMF file paths.
        string xmlPath = "code128_settings.xml";
        string outputPath = "code128_output.emf";

        // Verify that the XML settings file exists before attempting to import.
        if (!File.Exists(xmlPath))
        {
            Console.WriteLine($"XML settings file not found: {xmlPath}");
            return;
        }

        // Import barcode generation settings from the XML file.
        using (BarcodeGenerator generator = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            try
            {
                // Save the generated barcode as an EMF vector image.
                generator.Save(outputPath, BarCodeImageFormat.Emf);
                Console.WriteLine($"Barcode saved to {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a specific message if the exception relates to licensing for EMF export.
                if (ex.Message != null && ex.Message.IndexOf("evaluation", StringComparison.OrdinalIgnoreCase) >= 0)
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