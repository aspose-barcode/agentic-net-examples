// Title: Read Swiss Post International Mail barcode and save identifier to text file
// Description: Demonstrates how to read a Swiss Post International Mail PNG barcode using Aspose.BarCode's BarCodeReader with DecodeType.SwissPostParcel and write the decoded international identifier to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading and generation category. It showcases using BarcodeGenerator to create a Swiss Post Parcel barcode, BarCodeReader with DecodeType.SwissPostParcel to decode it, and System.IO to persist the result. Developers working with postal barcode symbologies often need to generate test images, read them, and store extracted data for further processing.
// Prompt: Read a Swiss Post International Mail PNG using BarCodeReader with DecodeType.SwissPostParcel and store the decoded international identifier in a txt file.
// Tags: barcode, swisspost, parcel, read, generate, png, txt, aspose.barcode, decode, encode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates (if needed), reads, and saves the identifier of a Swiss Post International Mail barcode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a sample barcode image if missing, reads it, and writes the decoded identifier to a text file.
    /// </summary>
    static void Main()
    {
        // Define temporary file paths for the barcode image and the output text file.
        string imagePath = Path.Combine(Path.GetTempPath(), "SwissPostInternationalMail.png");
        string outputPath = Path.Combine(Path.GetTempPath(), "SwissPostInternationalMail.txt");

        // --------------------------------------------------------------------
        // Ensure a barcode image exists – generate one if the file is absent.
        // --------------------------------------------------------------------
        if (!File.Exists(imagePath))
        {
            // Create a Swiss Post Parcel barcode with a sample international identifier.
            using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "RM999605013CH"))
            {
                // Adjust visual parameters: module size and bar height.
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                generator.Parameters.Barcode.BarHeight.Pixels = 40f;

                // Save the generated barcode as a PNG image.
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // -------------------------------------------------
        // Read the barcode from the PNG image file.
        // -------------------------------------------------
        string decodedText = null;
        if (File.Exists(imagePath))
        {
            // Load the image into a bitmap for processing.
            using (var bitmap = new Bitmap(imagePath))
            {
                // Initialize the reader for Swiss Post Parcel barcodes.
                using (var reader = new BarCodeReader(bitmap, DecodeType.SwissPostParcel))
                {
                    // Attempt to read all barcodes present in the image.
                    BarCodeResult[] results = reader.ReadBarCodes();

                    // If a barcode was found, capture its text.
                    if (results != null && results.Length > 0)
                    {
                        decodedText = results[0].CodeText;
                    }
                }
            }
        }
        else
        {
            Console.WriteLine("Barcode image file not found.");
        }

        // -------------------------------------------------
        // Write the decoded identifier to a text file.
        // -------------------------------------------------
        if (!string.IsNullOrEmpty(decodedText))
        {
            File.WriteAllText(outputPath, decodedText);
            Console.WriteLine($"Decoded identifier saved to: {outputPath}");
        }
        else
        {
            Console.WriteLine("No barcode data decoded.");
        }
    }
}