// Title: MacroPdf417 Barcode Generation from XML and PNG Export
// Description: Demonstrates creating a MacroPdf417 barcode, exporting its configuration to an XML file, importing the configuration back, and saving the resulting barcode as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation and import/export category. It showcases the use of BarcodeGenerator for creating MacroPdf417 barcodes, the ExportToXml and ImportFromXml methods for persisting and restoring generator settings, and the Save method for outputting images. Developers working with barcode automation often need to store generator configurations, share them across systems, or regenerate barcodes without redefining parameters, making these APIs essential for scalable barcode solutions.
// Prompt: Import a MacroPdf417 generator XML file and generate a PNG barcode image.
// Tags: macropdf417, barcode generation, xml import, png output, aspose.barcode, generation, importexport

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Provides a demonstration of exporting a MacroPdf417 barcode generator to XML,
/// importing it back, and saving the barcode as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the export, import, and image generation workflow.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "MacroPdf417Demo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define file paths for the XML configuration and the resulting PNG image
        string xmlPath = Path.Combine(tempDir, "generatorMacroPdf417.xml");
        string pngPath = Path.Combine(tempDir, "BarcodeFromXml.png");

        // --------------------------------------------------------------------
        // Step 1: Create a MacroPdf417 generator and export its state to XML
        // --------------------------------------------------------------------
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.MacroPdf417, "Aspose.Barcode"))
        {
            // Configure barcode appearance and MacroPdf417 specific parameters
            gen.Parameters.Barcode.XDimension.Pixels = 2f;
            gen.Parameters.Barcode.Pdf417.Columns = 4;
            gen.Parameters.Barcode.Pdf417.MacroPdf417FileID = 12345678;
            gen.Parameters.Barcode.Pdf417.MacroPdf417SegmentID = 1;
            gen.Parameters.Barcode.Pdf417.MacroPdf417SegmentsCount = 3;

            // Persist the generator configuration to an XML file
            gen.ExportToXml(xmlPath);
        }

        // Verify that the XML file was created successfully
        if (!File.Exists(xmlPath))
        {
            Console.WriteLine("Failed to create XML file at: " + xmlPath);
            return;
        }

        // --------------------------------------------------------------------
        // Step 2: Import the generator state from XML and generate a PNG image
        // --------------------------------------------------------------------
        using (BarcodeGenerator importedGen = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            // Save the barcode as a PNG image using the imported configuration
            importedGen.Save(pngPath, BarCodeImageFormat.Png);
        }

        // Confirm that the PNG image was generated
        if (File.Exists(pngPath))
        {
            Console.WriteLine("Barcode image generated successfully at: " + pngPath);
        }
        else
        {
            Console.WriteLine("Failed to generate barcode image.");
        }

        // Optional: Clean up temporary files and directory
        // Directory.Delete(tempDir, true);
    }
}