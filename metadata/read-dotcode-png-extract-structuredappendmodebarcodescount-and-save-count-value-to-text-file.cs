// Title: Read DotCode barcode, extract Structured Append count, and save to file
// Description: This example generates a DotCode barcode containing Structured Append metadata, reads the barcode to retrieve the StructuredAppendModeBarcodesCount, and writes the count to a text file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation and recognition for DotCode symbology, focusing on Structured Append metadata handling. It uses BarcodeGenerator for creating a DotCode image, BarCodeReader for decoding, and the Extended.DotCode properties to access Structured Append information. Developers working with multi-part DotCode barcodes can use this pattern to extract and persist metadata such as the total number of appended barcodes.
// Prompt: Read the DotCode PNG, extract StructuredAppendModeBarcodesCount and save count value to a text file.
// Tags: dotcode, structuredappend, barcode, generation, recognition, png, txt, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that creates a DotCode barcode with Structured Append metadata,
/// reads the barcode to obtain the StructuredAppendModeBarcodesCount, and saves the count to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "DotCodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated image and the output text file
        string imagePath = Path.Combine(tempFolder, "dotcode.png");
        string outputPath = Path.Combine(tempFolder, "count.txt");

        // Generate a DotCode barcode that includes Structured Append metadata
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "Sample"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;                     // Set barcode module size
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 7; // Total number of barcodes in the sequence
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 1;     // Identifier for this barcode within the sequence
            generator.Save(imagePath, BarCodeImageFormat.Png);                     // Save the barcode as a PNG image
        }

        int count = 0;

        // Verify that the barcode image was created before attempting to read it
        if (File.Exists(imagePath))
        {
            // Initialize a reader for DotCode symbology
            using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.DotCode))
            {
                // Iterate through detected barcodes (expecting only one)
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Extract the Structured Append count from the extended DotCode information
                    count = result.Extended.DotCode.StructuredAppendModeBarcodesCount;
                    break; // Process only the first result
                }
            }
        }
        else
        {
            Console.WriteLine("Barcode image not found at: " + imagePath);
        }

        // Write the extracted count value to a text file
        File.WriteAllText(outputPath, count.ToString());

        // Output the results to the console for verification
        Console.WriteLine("StructuredAppendModeBarcodesCount: " + count);
        Console.WriteLine("Count saved to: " + outputPath);
    }
}