// Title: Import BarCodeReader from XML, assign TIFF image, and decode PDF417 barcode
// Description: The program generates a PDF417 barcode saved as a TIFF image, exports the BarCodeReader configuration to XML, reimports it, assigns the image, and reads the barcode, finally writing the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading and configuration category. It demonstrates how to export and import BarCodeReader settings via XML, assign image sources, and decode specific symbologies such as PDF417. Developers often need to persist reader configurations, switch images at runtime, and extract decoded data for further processing.
// Prompt: Import BarCodeReader XML, assign TIFF image, set BarCodeReadType to DecodeType.Pdf417, and read barcodes Reassign the source image and BarCodeReadType after import; save decoded text to a local file.
// Tags: pdf417, barcode reading, tiff, xml, aspose.barcode, barcodegenerator, barcodereader

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates exporting a BarCodeReader configuration to XML, importing it back,
/// assigning a TIFF image, and decoding PDF417 barcodes using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, persists reader settings,
    /// reimports them, reads the barcode, and writes the decoded text to a file.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary working folder for all generated files
        string workFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // Define file paths for the TIFF image, XML state, and output text file
        string tiffPath = Path.Combine(workFolder, "barcode.tiff");
        string xmlPath = Path.Combine(workFolder, "readerState.xml");
        string outputPath = Path.Combine(workFolder, "decoded.txt");

        // Step 1: Generate a PDF417 barcode and save it as a TIFF image (if not already present)
        if (!File.Exists(tiffPath))
        {
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample PDF417 Text"))
            {
                generator.Save(tiffPath, BarCodeImageFormat.Tiff);
            }
        }

        // Step 2: Create a temporary BarCodeReader, configure it, and export its state to XML
        using (BarCodeReader tempReader = new BarCodeReader())
        {
            // Restrict decoding to PDF417 symbology
            tempReader.SetBarCodeReadType(DecodeType.Pdf417);
            // Optional setting: strip FNC characters from the result
            tempReader.BarcodeSettings.StripFNC = true;

            // Write the reader configuration to an XML file
            using (FileStream xmlStream = new FileStream(xmlPath, FileMode.Create, FileAccess.Write))
            {
                tempReader.ExportToXml(xmlStream);
            }
        }

        // Step 3: Import the previously saved BarCodeReader configuration, assign the TIFF image,
        // and decode the barcode
        List<string> decodedTexts = new List<string>();
        if (File.Exists(xmlPath) && File.Exists(tiffPath))
        {
            using (BarCodeReader reader = BarCodeReader.ImportFromXml(xmlPath))
            {
                // Reassign the source image and ensure the decode type is set to PDF417
                reader.SetBarCodeImage(tiffPath);
                reader.SetBarCodeReadType(DecodeType.Pdf417);

                // Perform the barcode reading operation
                BarCodeResult[] results = reader.ReadBarCodes();
                foreach (BarCodeResult result in results)
                {
                    decodedTexts.Add($"{result.CodeTypeName}: {result.CodeText}");
                }
            }
        }
        else
        {
            Console.WriteLine("Required files are missing. Ensure TIFF image and XML exist.");
        }

        // Step 4: Write the decoded barcode information to a local text file
        try
        {
            File.WriteAllLines(outputPath, decodedTexts);
            Console.WriteLine($"Decoded results saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}