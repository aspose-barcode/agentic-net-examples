// Title: Import BarCodeReader from XML, assign GIF image, decode PDF417 barcode, and save decoded text
// Description: This example demonstrates how to generate a PDF417 barcode, export a BarCodeReader's configuration to XML, import it back, assign a GIF image, decode the barcode, and write the decoded text to a file.
// Category-Description: The sample belongs to the Aspose.BarCode reading and configuration management category. It showcases key API classes such as BarcodeGenerator, BarCodeReader, DecodeType, and the ExportToXml/ImportFromXml methods. Typical scenarios include persisting reader settings, reusing configurations across sessions, and processing barcode images in various formats. Developers often need to generate barcodes, store reader state, and later decode images without reconfiguring the reader manually.
// Prompt: Import BarCodeReader XML, assign GIF image, set BarCodeReadType to DecodeType.Pdf417, and read barcodes Reassign the source image and BarCodeReadType after import; save decoded text to a local file.
// Tags: pdf417, barcode, generation, reading, xml, export, import, gif, decode, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode generation, reader state export/import, and decoding using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that runs the example workflow.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for all intermediate files
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define file paths for the generated GIF, exported XML, and final decoded text
        string gifPath = Path.Combine(tempDir, "barcode.gif");
        string xmlPath = Path.Combine(tempDir, "readerState.xml");
        string outputPath = Path.Combine(tempDir, "decoded.txt");

        // 1. Generate a PDF417 barcode and save it as a GIF image
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "1234567890"))
        {
            generator.Save(gifPath, BarCodeImageFormat.Gif);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(gifPath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // 2. Create a BarCodeReader, configure it for PDF417, and export its state to XML
        using (var reader = new BarCodeReader())
        {
            reader.SetBarCodeReadType(DecodeType.Pdf417);
            using (var ms = new MemoryStream())
            {
                reader.ExportToXml(ms);
                ms.Position = 0;
                File.WriteAllBytes(xmlPath, ms.ToArray());
            }
        }

        // Verify that the XML file was written correctly
        if (!File.Exists(xmlPath))
        {
            Console.WriteLine("Failed to export reader state to XML.");
            return;
        }

        // 3. Import the BarCodeReader from the XML file, assign the GIF image, and read barcodes
        using (var importedReader = BarCodeReader.ImportFromXml(xmlPath))
        {
            importedReader.SetBarCodeImage(gifPath);
            importedReader.SetBarCodeReadType(DecodeType.Pdf417);

            BarCodeResult[] results = importedReader.ReadBarCodes();

            // Collect decoded texts for later saving
            List<string> decodedTexts = new List<string>();
            foreach (BarCodeResult result in results)
            {
                if (!string.IsNullOrEmpty(result.CodeText))
                {
                    decodedTexts.Add(result.CodeText);
                    Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                }
            }

            // 4. Save all decoded texts to a local file
            File.WriteAllLines(outputPath, decodedTexts);
        }

        // Report final status to the user
        if (File.Exists(outputPath))
        {
            Console.WriteLine($"Decoded text saved to: {outputPath}");
        }
        else
        {
            Console.WriteLine("No decoded text was saved.");
        }

        // Optional cleanup of the temporary directory
        // Directory.Delete(tempDir, true);
    }
}