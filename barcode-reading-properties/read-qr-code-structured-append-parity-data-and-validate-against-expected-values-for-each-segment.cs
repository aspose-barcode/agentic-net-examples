// Title: Read QR Code Structured Append Parity and Validate Segments
// Description: Demonstrates generating QR Code parts with structured‑append metadata, computing parity, and validating each segment after decoding.
// Category-Description: This example belongs to the Aspose.BarCode QR Code generation and recognition category. It shows how to use BarcodeGenerator to create QR codes with StructuredAppend settings, and BarCodeReader to extract QR extended data such as total count, sequence index, and parity byte. Developers working with multi‑segment QR codes can learn how to assemble, encode, and verify structured‑append information using the API.
// Prompt: Read QR Code structured‑append parity data and validate against expected values for each segment.
// Tags: qr code, structured append, parity, barcode generation, barcode recognition, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Generates QR code segments with Structured Append metadata, then reads and validates the
/// parity, total count, and sequence index of each segment using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates temporary QR images, encodes structured‑append data,
    /// reads each image back, and prints validation results to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // --------------------------------------------------------------------
        // Prepare a temporary folder for generated QR code images
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "QrStructuredAppend_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // --------------------------------------------------------------------
        // Define the messages that will be split into separate QR code parts
        // --------------------------------------------------------------------
        string[] messages = new string[] { "FirstMessage", "SecondMessage" };
        int totalCount = messages.Length;

        // --------------------------------------------------------------------
        // Compute the parity byte (XOR of UTF‑16BE bytes) for all messages
        // --------------------------------------------------------------------
        byte parity = 0;
        foreach (string msg in messages)
        {
            foreach (char ch in msg)
            {
                if (ch <= 255)
                {
                    parity ^= (byte)ch;
                }
                else
                {
                    byte low = (byte)ch;
                    byte high = (byte)(ch >> 8);
                    parity ^= (byte)(low ^ high);
                }
            }
        }

        // --------------------------------------------------------------------
        // Generate QR code images with Structured Append metadata
        // --------------------------------------------------------------------
        string[] imagePaths = new string[totalCount];
        for (int i = 0; i < totalCount; i++)
        {
            string imagePath = Path.Combine(tempFolder, $"qr_part_{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, messages[i]))
            {
                // Set visual size
                generator.Parameters.Barcode.XDimension.Pixels = 4;

                // Configure Structured Append properties
                generator.Parameters.Barcode.QR.StructuredAppend.TotalCount = totalCount;
                generator.Parameters.Barcode.QR.StructuredAppend.SequenceIndicator = i;
                generator.Parameters.Barcode.QR.StructuredAppend.ParityByte = parity;

                // Save the QR code image
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
            imagePaths[i] = imagePath;
        }

        // --------------------------------------------------------------------
        // Read each QR code segment and validate its Structured Append data
        // --------------------------------------------------------------------
        Console.WriteLine("Validation Results:");
        for (int i = 0; i < totalCount; i++)
        {
            string path = imagePaths[i];
            if (!File.Exists(path))
            {
                Console.WriteLine($"File not found: {path}");
                continue;
            }

            using (var reader = new BarCodeReader(path, DecodeType.QR))
            {
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    var ext = result.Extended.QR;

                    // Extract Structured Append information from the decoded result
                    int readTotal = ext.StructuredAppendModeBarCodesQuantity;
                    int readIndex = ext.StructuredAppendModeBarCodeIndex;
                    int readParity = ext.StructuredAppendModeParityData;

                    // Compare with expected values
                    bool totalMatch = readTotal == totalCount;
                    bool indexMatch = readIndex == i;
                    bool parityMatch = readParity == parity;

                    // Output validation details
                    Console.WriteLine($"Segment {i}:");
                    Console.WriteLine($"  Expected TotalCount = {totalCount}, Read = {readTotal} => {(totalMatch ? "OK" : "FAIL")}");
                    Console.WriteLine($"  Expected Index = {i}, Read = {readIndex} => {(indexMatch ? "OK" : "FAIL")}");
                    Console.WriteLine($"  Expected Parity = {parity}, Read = {readParity} => {(parityMatch ? "OK" : "FAIL")}");
                    Console.WriteLine($"  CodeText: {result.CodeText}");
                }
            }
        }

        // --------------------------------------------------------------------
        // Cleanup temporary files and folder
        // --------------------------------------------------------------------
        try
        {
            foreach (var file in imagePaths)
            {
                if (File.Exists(file))
                    File.Delete(file);
            }
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignore any cleanup errors to avoid breaking the example flow
        }
    }
}