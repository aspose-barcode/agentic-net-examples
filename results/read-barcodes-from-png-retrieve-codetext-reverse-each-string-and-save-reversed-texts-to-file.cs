// Title: Read barcode from PNG, reverse its text, and write to a file
// Description: Demonstrates generating a Code128 barcode, reading it back, reversing the decoded text, and persisting the results.
// Category-Description: This example belongs to the Aspose.BarCode reading and generation category. It showcases the BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and common post‑processing of CodeText. Developers often need to extract barcode data, transform it, and store it for downstream processing, such as logging, analytics, or custom business logic.
// Prompt: Read barcodes from a PNG, retrieve CodeText, reverse each string, and save the reversed texts to a file.
// Tags: barcode, code128, barcode-generation, barcode-reading, png, text-file, reverse-string, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a Code128 barcode, reads it, reverses the decoded text, and saves the results.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Performs barcode generation, reading, text reversal, and file output.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to hold the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated PNG image and the output text file
        string barcodePath = Path.Combine(tempFolder, "sample.png");
        string outputPath = Path.Combine(tempFolder, "reversed.txt");

        // Generate a sample Code128 barcode image containing the text "HelloWorld"
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "HelloWorld"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found: " + barcodePath);
            return;
        }

        // Read all barcodes from the image and collect reversed code texts
        var reversedTexts = new System.Collections.Generic.List<string>();
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            BarCodeResult[] results = reader.ReadBarCodes();
            foreach (BarCodeResult result in results)
            {
                // Ensure the decoded text is not null or empty before processing
                if (!string.IsNullOrEmpty(result.CodeText))
                {
                    // Reverse the characters of the decoded text
                    char[] chars = result.CodeText.ToCharArray();
                    Array.Reverse(chars);
                    reversedTexts.Add(new string(chars));
                }
            }
        }

        // Write the reversed texts to the output file, one line per barcode
        File.WriteAllLines(outputPath, reversedTexts);
        Console.WriteLine("Reversed texts saved to: " + outputPath);
    }
}