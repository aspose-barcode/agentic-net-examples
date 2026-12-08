// Title: Load XML BarCodeReader state, set image, and re-export to XML
// Description: Demonstrates loading a saved BarCodeReader state from an XML file, assigning the barcode image, and exporting the updated state back to a new XML file.
// Category-Description: This example belongs to the Aspose.BarCode state management category, showcasing how to persist and restore BarCodeReader settings using XML. It highlights key API classes such as BarCodeReader, BarcodeGenerator, and methods ImportFromXml and ExportToXml. Typical use cases include saving recognition configurations for later reuse, batch processing, or sharing settings across applications. Developers often need to serialize reader states, modify image sources, and re-serialize for consistent barcode processing workflows.
// Prompt: Write a script that loads an XML state, sets an image, and re‑exports the state to a file.
// Tags: barcode, xml, state, import, export, image, aspose.barcode, code128, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a barcode, saves the reader state to XML,
/// imports the state, reassigns the image, and exports the updated state.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the barcode generation,
    /// state export/import, and displays file locations.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary working folder to store generated files
        string workFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // Define file paths for the barcode image and the two XML state files
        string imagePath = Path.Combine(workFolder, "barcode.png");
        string xmlPath1 = Path.Combine(workFolder, "readerState1.xml");
        string xmlPath2 = Path.Combine(workFolder, "readerState2.xml");

        // Generate a sample Code128 barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Create a BarCodeReader, configure specific settings, and export its state to XML
        using (var reader = new BarCodeReader(imagePath, (SingleDecodeType)DecodeType.Code128))
        {
            // Example configuration: strip FNC characters and use a small X-dimension
            reader.BarcodeSettings.StripFNC = true;
            reader.QualitySettings.XDimension = XDimensionMode.Small;

            // Export the current recognition state to the first XML file
            reader.ExportToXml(xmlPath1);
        }

        // Import the previously saved state, set the barcode image again, and re‑export
        using (var importedReader = BarCodeReader.ImportFromXml(xmlPath1))
        {
            // After importing, the image source must be assigned explicitly
            importedReader.SetBarCodeImage(imagePath);

            // Export the updated state to a second XML file
            importedReader.ExportToXml(xmlPath2);
        }

        // Output the locations of the generated files for verification
        Console.WriteLine("Barcode image: " + imagePath);
        Console.WriteLine("First XML state: " + xmlPath1);
        Console.WriteLine("Second XML state: " + xmlPath2);
    }
}