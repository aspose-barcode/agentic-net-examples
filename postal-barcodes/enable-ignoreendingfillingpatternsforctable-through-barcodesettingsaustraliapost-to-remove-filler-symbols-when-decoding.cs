// Title: Decode Australia Post CTable Barcode and Save CodeText to File
// Description: Demonstrates how to decode an Australia Post barcode using Aspose.BarCode, ignore ending filler patterns, and write the extracted CodeText to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode decoding category, illustrating the use of BarCodeReader with DecodeType.AustraliaPost, configuring BarcodeSettings.AustraliaPost properties such as CustomerInformationInterpretingType and IgnoreEndingFillingPatternsForCTable. Typical use cases include processing Australia Post shipping labels, extracting customer information, and handling CTable symbology where filler symbols need to be ignored. Developers working with barcode recognition, especially for postal services, can refer to this snippet for guidance on setting up the reader, iterating results, and persisting decoded data.
// Prompt: Enable IgnoreEndingFillingPatternsForCTable through BarcodeSettings.AustraliaPost to remove filler symbols when decoding CTable barcodes. Read a supplied Australia Post PNG and save CodeText to a local text file.
// Tags: australia post,barcode decoding,ctable,ignoreendingfillingpatterns,aspose.barcode,code text output,text file

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads an Australia Post barcode (CTable) from an image,
/// disables ending filler patterns, and writes the decoded CodeText values to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts optional command‑line arguments: input image path and output text file path.
    /// </summary>
    /// <param name="args">Command‑line arguments.</param>
    static void Main(string[] args)
    {
        // Determine the input image path: use argument if valid, otherwise fall back to default.
        string inputPath;
        if (args.Length > 0 && File.Exists(args[0]))
        {
            inputPath = args[0];
        }
        else
        {
            const string defaultInput = "AustraliaPost.png";
            if (File.Exists(defaultInput))
            {
                inputPath = defaultInput;
            }
            else
            {
                Console.WriteLine("Input image file not found.");
                return;
            }
        }

        // Determine the output text file path: use second argument if provided, otherwise default.
        string outputPath = args.Length > 1 ? args[1] : "CodeText.txt";

        try
        {
            // Initialize the barcode reader for Australia Post symbology.
            using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AustraliaPost))
            {
                // Configure reader to interpret CTable customer information and ignore filler patterns.
                reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.CTable;
                reader.BarcodeSettings.AustraliaPost.IgnoreEndingFillingPatternsForCTable = true;

                // Collect non‑empty CodeText values from all detected barcodes.
                var codeTexts = new System.Collections.Generic.List<string>();
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    if (!string.IsNullOrEmpty(result.CodeText))
                    {
                        codeTexts.Add(result.CodeText);
                    }
                }

                // Write the collected CodeText values to the output file, or report if none were found.
                if (codeTexts.Count > 0)
                {
                    File.WriteAllLines(outputPath, codeTexts);
                    Console.WriteLine($"Decoded {codeTexts.Count} barcode(s). CodeText saved to '{outputPath}'.");
                }
                else
                {
                    Console.WriteLine("No barcode detected in the image.");
                }
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}