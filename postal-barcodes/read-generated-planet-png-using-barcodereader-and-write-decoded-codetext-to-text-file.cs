// Title: Read Planet barcode from PNG and write decoded text to a file
// Description: This example generates a Planet barcode image, reads the barcode using Aspose.BarCode's BarCodeReader, and writes the decoded CodeText to a text file.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition workflows. It uses BarcodeGenerator to create a barcode image and BarCodeReader to decode it, covering common scenarios such as creating barcodes for data exchange and extracting information from scanned images. Developers working with barcode symbologies, image formats, and file I/O will find this pattern useful.
// Prompt: Read a generated Planet PNG using BarCodeReader and write the decoded CodeText to a text file.
// Tags: planet, barcode, generation, recognition, png, txt, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a Planet barcode, reading it back, and saving the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode image, decodes it, and writes the result to a text file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store the generated image and output file.
        string tempFolder = Path.Combine(Path.GetTempPath(), "PlanetDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the barcode image and the decoded text output.
        string imagePath = Path.Combine(tempFolder, "planet.png");
        string outputPath = Path.Combine(tempFolder, "decoded.txt");

        // Generate a Planet barcode image with the specified code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Planet, "990000837284"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was successfully created.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create the barcode image.");
            return;
        }

        // Read the barcode from the generated PNG file.
        using (var reader = new BarCodeReader(imagePath, DecodeType.Planet))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            // If a barcode was detected and the CodeText is not empty, write it to the output file.
            if (results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText))
            {
                string decodedText = results[0].CodeText;
                File.WriteAllText(outputPath, decodedText);
                Console.WriteLine($"Decoded CodeText written to: {outputPath}");
            }
            else
            {
                Console.WriteLine("No barcode detected or CodeText is empty.");
            }
        }
    }
}