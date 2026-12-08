// Title: Change QR payload after importing generator state and export updated state to XML
// Description: Demonstrates generating a QR code, exporting its generator state to an XML file, importing that state, modifying the QR payload, and saving the updated barcode image and XML.
// Category-Description: This example belongs to the Aspose.BarCode generation and state management category. It showcases the use of BarcodeGenerator for QR code creation, the ExportToXml and ImportFromXml methods for persisting and restoring generator settings, and how to modify CodeText after import. Developers working with dynamic barcode content, batch processing, or stateful barcode workflows commonly use these APIs to streamline updates without recreating settings from scratch.
// Prompt: Change QR payload after import and export the updated generator state to a new XML file.
// Tags: qr, barcode, import, export, xml, generator, aspose.barcode, image, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR code, exports its state, imports it,
/// modifies the payload, and re-exports the updated state.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs QR code generation, state export/import,
    /// payload modification, and saves resulting images and XML files.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // Prepare a temporary working folder for all generated files.
        // ------------------------------------------------------------
        string workFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // ------------------------------------------------------------
        // 1. Generate the initial QR barcode and export its state.
        // ------------------------------------------------------------
        string initialText = "Original QR payload";
        string xmlPath1 = Path.Combine(workFolder, "qr_state_original.xml");
        string imagePath1 = Path.Combine(workFolder, "qr_original.png");

        using (var generator = new BarcodeGenerator(EncodeTypes.QR, initialText))
        {
            // Optional: adjust module size for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated QR code as a PNG image.
            generator.Save(imagePath1, BarCodeImageFormat.Png);

            // Export the generator's configuration and state to an XML file.
            generator.ExportToXml(xmlPath1);
        }

        // ------------------------------------------------------------
        // 2. Import the saved state, modify the QR payload, and re-export.
        // ------------------------------------------------------------
        string updatedText = "Updated QR payload";
        string xmlPath2 = Path.Combine(workFolder, "qr_state_updated.xml");
        string imagePath2 = Path.Combine(workFolder, "qr_updated.png");

        using (var importedGenerator = BarcodeGenerator.ImportFromXml(xmlPath1))
        {
            // Update the QR code's payload (CodeText) after import.
            importedGenerator.CodeText = updatedText;

            // Save the updated QR code as a new PNG image.
            importedGenerator.Save(imagePath2, BarCodeImageFormat.Png);

            // Export the updated generator state to a new XML file.
            importedGenerator.ExportToXml(xmlPath2);
        }

        // ------------------------------------------------------------
        // Output the file paths for verification purposes.
        // ------------------------------------------------------------
        Console.WriteLine("Original XML: " + xmlPath1);
        Console.WriteLine("Original Image: " + imagePath1);
        Console.WriteLine("Updated XML: " + xmlPath2);
        Console.WriteLine("Updated Image: " + imagePath2);
    }
}