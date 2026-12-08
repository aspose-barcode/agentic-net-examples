// Title: Export and Restore BarCodeReader Settings via XML
// Description: Demonstrates how to export BarCodeReader configuration to an XML file, then import it, assign an image and decode type, and export the restored settings again.
// Category-Description: This example belongs to the Aspose.BarCode settings management category. It showcases the BarCodeReader class, its BarcodeSettings and QualitySettings, and the XML import/export API. Typical use cases include persisting reader configurations, sharing settings across applications, and automating barcode decoding workflows. Developers often need to save, modify, and reload reader settings without rebuilding them programmatically.
// Prompt: Restore supplied BarCodeReader XML settings and export them to a new local XML file.
// Tags: barcode, xml, export, import, settings, reader, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Provides a simple console demonstration of exporting, importing, and re‑exporting
/// BarCodeReader settings using XML files.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR barcode image, saves reader settings to XML,
    /// restores those settings, assigns the image and decode type, and saves the restored settings.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a unique working folder in the system temporary directory.
        // --------------------------------------------------------------------
        string workFolder = Path.Combine(Path.GetTempPath(), "BarCodeReaderXmlDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // --------------------------------------------------------------------
        // Define file paths for the sample image and the XML settings files.
        // --------------------------------------------------------------------
        string sampleImagePath = Path.Combine(workFolder, "sample.png");
        string originalXmlPath = Path.Combine(workFolder, "originalReaderSettings.xml");
        string restoredXmlPath = Path.Combine(workFolder, "restoredReaderSettings.xml");

        // --------------------------------------------------------------------
        // Generate a QR barcode image and save it as PNG.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "SampleText"))
        {
            generator.Save(sampleImagePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Create a BarCodeReader, configure its settings, and export those settings to XML.
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader())
        {
            // Enable stripping of FNC characters from the decoded data.
            reader.BarcodeSettings.StripFNC = true;

            // Use a small X‑dimension for higher scanning precision.
            reader.QualitySettings.XDimension = XDimensionMode.Small;

            // Persist the configured settings to an XML file.
            reader.ExportToXml(originalXmlPath);
        }

        // --------------------------------------------------------------------
        // Import the previously saved settings, associate the sample image,
        // specify the decode type, and export the restored configuration.
        // --------------------------------------------------------------------
        using (var importedReader = BarCodeReader.ImportFromXml(originalXmlPath))
        {
            // Assign the barcode image that will be processed.
            importedReader.SetBarCodeImage(sampleImagePath);

            // Restrict decoding to QR codes only.
            importedReader.SetBarCodeReadType(DecodeType.QR);

            // Save the restored settings to a new XML file.
            importedReader.ExportToXml(restoredXmlPath);
        }

        // --------------------------------------------------------------------
        // Output the locations of the generated files for verification.
        // --------------------------------------------------------------------
        Console.WriteLine("Sample barcode image: " + sampleImagePath);
        Console.WriteLine("Original reader settings exported to: " + originalXmlPath);
        Console.WriteLine("Restored reader settings exported to: " + restoredXmlPath);
    }
}