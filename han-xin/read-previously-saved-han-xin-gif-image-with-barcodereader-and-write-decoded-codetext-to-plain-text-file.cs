// Title: Decode Han Xin barcode from GIF and save text
// Description: Demonstrates how to load a saved Han Xin barcode image (GIF), decode it using Aspose.BarCode BarCodeReader, and write the extracted CodeText to a plain text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with specific DecodeType (HanXin) to extract data from image files. Typical scenarios include processing scanned or generated barcode images in batch jobs, converting barcode content to text for further processing, or archiving. Developers often need to read various symbologies, handle missing files, and output results to files or databases.
// Prompt: Read a previously saved Han Xin GIF image with BarCodeReader and write the decoded CodeText to a plain text file.
// Tags: hanxin, barcode, decoding, textfile, aspose.barcode, barcodereader

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a Han Xin barcode from a GIF image and writes the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the input GIF file containing the Han Xin barcode and the output text file path.
        string inputPath = "hanxin.gif";
        string outputPath = "decoded.txt";

        // Verify that the input file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize the BarCodeReader for the Han Xin symbology using the specified image file.
        using (var reader = new BarCodeReader(inputPath, DecodeType.HanXin))
        {
            // Attempt to read all barcodes present in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // If at least one barcode is detected and its CodeText is not empty, write it to the output file.
            if (results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText))
            {
                File.WriteAllText(outputPath, results[0].CodeText);
                Console.WriteLine($"Decoded text written to {outputPath}");
            }
            else
            {
                // Inform the user that no barcode was detected or the decoded text is empty.
                Console.WriteLine("No barcode detected or CodeText is empty.");
            }
        }
    }
}