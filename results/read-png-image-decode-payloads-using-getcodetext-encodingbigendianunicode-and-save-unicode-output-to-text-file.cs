// Title: Decode QR Code from PNG using BigEndianUnicode and save to text file
// Description: This example reads a PNG image containing a QR code, decodes its payload using BigEndianUnicode encoding, and writes the resulting Unicode text to a file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition and generation for QR symbology. It shows how to create a QR code image, read it with BarCodeReader, retrieve the encoded text with a specific encoding, and persist the result. Developers working with barcode scanning, Unicode data extraction, or file output will find this pattern useful.
// Prompt: Read a PNG image, decode payloads using GetCodeText(Encoding.BigEndianUnicode), and save the Unicode output to a text file.
// Tags: qr, barcode, decode, unicode, bigendianunicode, png, textfile, aspose.barcode, generation, recognition

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a QR code, reads it using a specific encoding,
/// and saves the decoded Unicode text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define temporary folder for demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        if (!Directory.Exists(tempFolder))
        {
            Directory.CreateDirectory(tempFolder);
        }

        // Paths for the sample image and the decoded output
        string imagePath = Path.Combine(tempFolder, "sample.png");
        string outputPath = Path.Combine(tempFolder, "decoded.txt");

        // Ensure a PNG barcode image exists; generate one if missing
        if (!File.Exists(imagePath))
        {
            string sampleText = "Sample Unicode 文本";
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR))
            {
                // Set the code text with BigEndianUnicode encoding
                generator.SetCodeText(sampleText, Encoding.BigEndianUnicode);
                // Save the generated QR code as a PNG file
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // Read and decode the barcode using BigEndianUnicode encoding
        StringBuilder decodedBuilder = new StringBuilder();
        if (File.Exists(imagePath))
        {
            using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.QR))
            {
                // Iterate through all detected barcodes (should be one in this case)
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Retrieve the decoded text with the specified encoding
                    string decoded = result.GetCodeText(Encoding.BigEndianUnicode);
                    decodedBuilder.AppendLine(decoded);
                }
            }

            // Save decoded Unicode text to a file using UTF-16 (Unicode) encoding
            File.WriteAllText(outputPath, decodedBuilder.ToString(), Encoding.Unicode);
            Console.WriteLine($"Decoded text saved to: {outputPath}");
        }
        else
        {
            Console.WriteLine($"Image file not found: {imagePath}");
        }
    }
}