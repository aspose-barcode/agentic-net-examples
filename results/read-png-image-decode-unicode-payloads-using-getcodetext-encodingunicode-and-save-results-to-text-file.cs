// Title: Decode QR Code from PNG and save Unicode text to file
// Description: Demonstrates reading a PNG image, extracting QR code data using Aspose.BarCode, and writing the Unicode payload to a UTF‑8 text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to use BarCodeReader with DecodeType.QR to decode barcodes from images. It highlights key API classes such as BarCodeReader, BarCodeResult, and GetCodeText with Unicode encoding. Typical use cases include processing scanned QR codes in desktop or server applications and persisting decoded information for further processing.
// Prompt: Read a PNG image, decode Unicode payloads using GetCodeText(Encoding.Unicode), and save the results to a text file.
// Tags: qr, barcode, decoding, unicode, text file, aspose.barcode, csharp

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a PNG image, decoding QR barcodes, and saving Unicode text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Reads "barcode.png", decodes any QR codes, and writes results to "decoded.txt".
    /// </summary>
    static void Main()
    {
        // Build full paths for input PNG and output text file based on the current directory.
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "decoded.txt");

        // Verify that the input image exists before attempting to process it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine("Input file not found: " + inputPath);
            return;
        }

        try
        {
            // Initialize the barcode reader for QR codes using the input image.
            using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.QR))
            {
                // Open a StreamWriter to create/overwrite the output text file with UTF‑8 encoding.
                using (StreamWriter writer = new StreamWriter(outputPath, false, Encoding.UTF8))
                {
                    bool anyFound = false;

                    // Iterate through all detected barcodes in the image.
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        // Decode the barcode text using Unicode encoding.
                        string decoded = result.GetCodeText(Encoding.Unicode);
                        // Write each decoded string as a separate line in the output file.
                        writer.WriteLine(decoded);
                        anyFound = true;
                    }

                    // Provide console feedback based on whether any barcodes were found.
                    if (!anyFound)
                    {
                        Console.WriteLine("No barcodes detected in the image.");
                    }
                    else
                    {
                        Console.WriteLine("Decoded text saved to: " + outputPath);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.WriteLine("Error processing barcode: " + ex.Message);
        }
    }
}