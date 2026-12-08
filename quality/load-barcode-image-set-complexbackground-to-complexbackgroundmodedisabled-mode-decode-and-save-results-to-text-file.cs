// Title: Decode QR Code from Image with Complex Background Disabled
// Description: Demonstrates loading a QR code image, disabling complex background detection, decoding the barcode, and writing the results to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to configure the BarCodeReader's QualitySettings, specifically the ComplexBackground property, to improve decoding accuracy on images with simple backgrounds. It shows typical usage of BarCodeReader, DecodeType, and BarCodeResult classes for reading QR codes and exporting results, a common task for developers integrating barcode scanning into .NET applications.
// Prompt: Load a barcode image, set ComplexBackground to ComplexBackgroundMode.Disabled mode, decode, and save results to a text file.
// Tags: qr, barcode, decoding, complexbackground, aspose.barcode, c#, file-io

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a QR code from an image file, disables complex background detection,
/// decodes the barcode, and writes the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input image path and output text file path.
        string inputImagePath = "barcode.png";
        string outputTextPath = "decode_results.txt";

        // Verify that the input image file exists before proceeding.
        if (!File.Exists(inputImagePath))
        {
            Console.WriteLine($"Input file not found: {inputImagePath}");
            return;
        }

        try
        {
            // Initialize the barcode reader for QR codes using the specified image.
            using (BarCodeReader reader = new BarCodeReader(inputImagePath, DecodeType.QR))
            {
                // Disable complex background detection to improve decoding on simple images.
                reader.QualitySettings.ComplexBackground = ComplexBackgroundMode.Disabled;

                // Perform the decoding operation and retrieve all detected barcodes.
                var results = reader.ReadBarCodes();

                // Write decoding results to the output text file.
                using (StreamWriter writer = new StreamWriter(outputTextPath, false))
                {
                    if (results.Length == 0)
                    {
                        writer.WriteLine("No barcodes found.");
                    }
                    else
                    {
                        foreach (BarCodeResult result in results)
                        {
                            // Output each barcode's type and decoded text.
                            writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                        }
                    }
                }

                Console.WriteLine($"Decoding completed. Results saved to {outputTextPath}");
            }
        }
        catch (Exception ex)
        {
            // Handle any errors that occur during the decoding process.
            Console.WriteLine($"Error during barcode decoding: {ex.Message}");
        }
    }
}