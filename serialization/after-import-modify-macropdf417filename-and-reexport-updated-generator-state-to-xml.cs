// Title: MacroPdf417 Barcode Generation, XML Export/Import, and Modification Example
// Description: Demonstrates creating a MacroPdf417 barcode, exporting its generator state to XML, importing it back, modifying the file name, and re‑exporting.
// Category-Description: This example belongs to the Aspose.BarCode generation and serialization category. It showcases the BarcodeGenerator class for creating MacroPdf417 barcodes, the ExportToXml/ImportFromXml methods for persisting generator settings, and typical scenarios where developers need to adjust barcode parameters after deserialization, such as batch processing or dynamic updates.
// Prompt: After import, modify MacroPdf417FileName and re-export the updated generator state to XML.
// Tags: macropdf417, barcode, generation, xml, import, export, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates creating a MacroPdf417 barcode, exporting its configuration to XML,
/// importing it back, modifying a property, and saving the updated barcode image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the demo. Executes the generation, export, import, modification,
    /// and re‑export workflow for a MacroPdf417 barcode.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary working directory and file paths
        string tempDir = Path.Combine(Path.GetTempPath(), "MacroPdf417Demo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string xmlPath = Path.Combine(tempDir, "generator.xml");
        string xmlPathModified = Path.Combine(tempDir, "generator_modified.xml");
        string imagePath = Path.Combine(tempDir, "barcode.png");
        string modifiedImagePath = Path.Combine(tempDir, "barcode_modified.png");

        // --------------------------------------------------------------------
        // 1. Create a barcode generator, configure MacroPdf417 settings,
        //    export the generator state to XML, and save the initial image.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.MacroPdf417, "SampleText"))
        {
            // Set visual and encoding parameters
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Parameters.Barcode.Pdf417.Columns = 4;

            // Configure MacroPdf417 specific properties
            generator.Parameters.Barcode.Pdf417.MacroPdf417FileID = 12345678;
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentID = 1;
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentsCount = 2;
            generator.Parameters.Barcode.Pdf417.MacroPdf417FileName = "originalFile";

            // Persist the generator configuration to XML
            generator.ExportToXml(xmlPath);

            // Render and save the barcode image
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // 2. Import the previously saved generator state from XML,
        //    modify the MacroPdf417FileName, re‑export the updated state,
        //    and save the modified barcode image.
        // --------------------------------------------------------------------
        using (var importedGen = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            // Update the file name property after import
            importedGen.Parameters.Barcode.Pdf417.MacroPdf417FileName = "updatedFile";

            // Export the modified configuration to a new XML file
            importedGen.ExportToXml(xmlPathModified);

            // Render and save the updated barcode image
            importedGen.Save(modifiedImagePath, BarCodeImageFormat.Png);
        }

        // Inform the user where the demo files are located
        Console.WriteLine("Demo completed. Files are located at:");
        Console.WriteLine(tempDir);
    }
}