// Title: Export DataMatrix Generator Settings to XML
// Description: Demonstrates how to export the configuration of a DataMatrix barcode generator to an XML file using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure a BarcodeGenerator (key class) for DataMatrix symbology, adjust specific parameters, and persist those settings to an XML file. Developers often need to save and reuse barcode settings across applications or environments, making export/import of generator configurations a common task.
// Prompt: Export the DataMatrix generator settings to "datamatrix_settings.xml".
// Tags: datamatrix, barcode, export, xml, settings, aspose.barcode, generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an example that exports DataMatrix barcode generator settings to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Configures a DataMatrix generator and saves its settings to "datamatrix_settings.xml".
    /// </summary>
    static void Main()
    {
        // Define the output XML file path
        const string xmlPath = "datamatrix_settings.xml";

        // Create a DataMatrix barcode generator with sample text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SampleText"))
        {
            // Configure generator parameters
            generator.Parameters.Barcode.XDimension.Pixels = 4;                     // Set module size in pixels
            generator.Parameters.Barcode.DataMatrix.EccType = DataMatrixEccType.Ecc200; // Choose ECC200 error correction

            // Export the current generator configuration to an XML file
            generator.ExportToXml(xmlPath);
        }

        // Inform the user that the export was successful
        Console.WriteLine($"DataMatrix generator settings exported to {xmlPath}");
    }
}