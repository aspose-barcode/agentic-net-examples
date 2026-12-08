// Title: XML Serialization Wrapper for Aspose.BarCode Reader
// Description: Demonstrates how to wrap Aspose.BarCode's BarCodeReader to export and import its state via XML and reassign the barcode image from a folder.
// Category-Description: This example belongs to the Aspose.BarCode serialization and image handling category. It showcases the use of BarCodeReader, BarcodeGenerator, and related classes to persist reader configuration to XML, reload it, and point the reader to a new image file. Developers working with barcode scanning automation often need to save and restore reader settings, making XML serialization a practical approach for configuration management and repeatable scans.
// Prompt: Write a wrapper class that abstracts XML serialization of the reader and reassigns the image from a folder.
// Tags: barcode, symbology, serialization, xml, reader, wrapper, aspose.barcode, image handling

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Provides a disposable wrapper around <see cref="BarCodeReader"/> that
/// abstracts XML export/import of the reader state and allows reassigning
/// the barcode image from a specified folder.
/// </summary>
class BarcodeReaderXmlWrapper : IDisposable
{
    private BarCodeReader _reader;

    /// <summary>
    /// Initializes a new instance of <see cref="BarcodeReaderXmlWrapper"/>
    /// using the image at <paramref name="imagePath"/> and the specified decode type.
    /// </summary>
    /// <param name="imagePath">Full path to the barcode image file.</param>
    /// <param name="decodeType">The barcode symbology to decode.</param>
    public BarcodeReaderXmlWrapper(string imagePath, BaseDecodeType decodeType)
    {
        // Cast to SingleDecodeType as required by the BarCodeReader constructor overload.
        SingleDecodeType singleDecode = (SingleDecodeType)decodeType;
        _reader = new BarCodeReader(imagePath, singleDecode);
    }

    /// <summary>
    /// Exports the current reader state to an XML file.
    /// </summary>
    /// <param name="xmlPath">Destination path for the XML file.</param>
    public void Export(string xmlPath)
    {
        _reader.ExportToXml(xmlPath);
    }

    /// <summary>
    /// Imports a previously exported reader state from XML and reassigns the image.
    /// </summary>
    /// <param name="xmlPath">Path to the XML file containing the saved state.</param>
    /// <param name="newImagePath">Path to the barcode image to associate with the imported reader.</param>
    public void Import(string xmlPath, string newImagePath)
    {
        // Dispose the existing reader before importing a new instance.
        _reader.Dispose();
        _reader = BarCodeReader.ImportFromXml(xmlPath);
        // Reassign the barcode image to the imported reader.
        _reader.SetBarCodeImage(newImagePath);
    }

    /// <summary>
    /// Reads barcodes from the current image and writes the results to the console.
    /// </summary>
    public void ReadAndPrint()
    {
        foreach (BarCodeResult result in _reader.ReadBarCodes())
        {
            Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
        }
    }

    /// <summary>
    /// Releases all resources used by the underlying <see cref="BarCodeReader"/>.
    /// </summary>
    public void Dispose()
    {
        _reader?.Dispose();
    }
}

class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR barcode, demonstrates XML export/import,
    /// and reassigns the image using the <see cref="BarcodeReaderXmlWrapper"/>.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for all demo files.
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the barcode image and the XML state file.
        string barcodePath = Path.Combine(tempFolder, "sample.png");
        string xmlPath = Path.Combine(tempFolder, "readerState.xml");

        // Generate a sample QR barcode and save it as a PNG file.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello Aspose"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the image was created successfully.
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Use the wrapper to read, export state, import state, and read again.
        using (var wrapper = new BarcodeReaderXmlWrapper(barcodePath, DecodeType.QR))
        {
            Console.WriteLine("Initial read:");
            wrapper.ReadAndPrint();

            // Export the current reader configuration to XML.
            wrapper.Export(xmlPath);
            Console.WriteLine($"Exported reader state to: {xmlPath}");

            // Re-import the saved state and reassign the same image.
            wrapper.Import(xmlPath, barcodePath);
            Console.WriteLine("Read after importing state:");
            wrapper.ReadAndPrint();
        }

        // Optional cleanup of the temporary folder.
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Suppress any errors during cleanup.
        }
    }
}