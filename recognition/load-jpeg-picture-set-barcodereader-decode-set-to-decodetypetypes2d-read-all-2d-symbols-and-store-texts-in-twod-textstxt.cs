// Title: Read 2D Barcodes from JPEG and Save Texts to File
// Description: Demonstrates loading a JPEG image, using Aspose.BarCode BarCodeReader with DecodeType.Types2D to detect all 2D symbols, and writing the decoded texts to a text file.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, showing how to work with 2D barcode symbologies such as QR codes. It uses BarCodeReader with DecodeType.Types2D and BarcodeGenerator for sample image creation. Developers often need to extract data from images containing multiple 2D barcodes and store the results for further processing.
// Prompt: Load a JPEG picture, set BarCodeReader decode set to DecodeType.Types2D, read all 2D symbols, and store texts in twoD_texts.txt.
// Tags: qr, 2d, barcode, decode, textfile, aspose.barcode, barcodereader, barcodegenerator

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads all 2D barcodes from a JPEG image and saves their texts to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads or creates a JPEG image, extracts 2D barcode texts, and writes them to "twoD_texts.txt".
    /// </summary>
    static void Main()
    {
        // Build full paths for the input image and output text file.
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "sample.jpg");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "twoD_texts.txt");

        // If the JPEG does not exist, generate a sample QR code image for demonstration.
        if (!File.Exists(imagePath))
        {
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Text"))
            {
                // Set pixel size for the QR code modules.
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                // Save the generated barcode as a JPEG file.
                generator.Save(imagePath, BarCodeImageFormat.Jpeg);
            }
        }

        // Verify that the image file now exists; abort if it cannot be found or created.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Image file not found and could not be created.");
            return;
        }

        // Collect decoded barcode texts.
        List<string> texts = new List<string>();

        // Initialize the reader to decode only 2D barcode types.
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Types2D))
        {
            // Iterate through all detected barcodes.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Add non‑empty decoded text to the list.
                if (!string.IsNullOrEmpty(result.CodeText))
                {
                    texts.Add(result.CodeText);
                }
            }
        }

        // Write the collected texts to the output file, handling any I/O errors.
        try
        {
            File.WriteAllLines(outputPath, texts);
            Console.WriteLine($"Extracted {texts.Count} barcode(s). Texts saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error writing output file: {ex.Message}");
        }
    }
}