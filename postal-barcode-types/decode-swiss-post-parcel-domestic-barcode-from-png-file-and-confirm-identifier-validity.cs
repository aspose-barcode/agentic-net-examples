// Title: Decode Swiss Post Parcel domestic barcode from PNG
// Description: Demonstrates how to read a Swiss Post Parcel domestic barcode from a PNG image and verify its identifier format.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with DecodeType.SwissPostParcel. It shows typical steps for loading an image, extracting barcode data, and performing basic validation of the 18‑digit identifier. Developers working with postal barcode standards often need to decode images and confirm identifier correctness, making this a common pattern in logistics and shipping applications.
// Prompt: Decode a Swiss Post Parcel domestic barcode from a PNG file and confirm identifier validity.
// Tags: barcode, swisspost, parcel, domestic, decode, validation, png, aspose.barcode, barcodereader

using System;
using System.IO;
using System.Text.RegularExpressions;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that decodes a Swiss Post Parcel domestic barcode from an image file
/// and validates the identifier format.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads the barcode from the specified PNG file, outputs its type and data,
    /// and checks whether the identifier conforms to the Swiss Post domestic format.
    /// </summary>
    static void Main()
    {
        // Path to the PNG image containing the barcode
        string imagePath = "SwissPostDomestic.png";

        // Verify that the file exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for Swiss Post Parcel barcodes
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.SwissPostParcel))
        {
            // Read all barcodes found in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Process each detected barcode
            foreach (BarCodeResult result in results)
            {
                // Output barcode type and raw data
                Console.WriteLine($"Barcode type: {result.CodeTypeName}, Barcode Data: {result.CodeText}");

                // Validate the identifier according to Swiss Post domestic rules
                bool isValid = ValidateSwissPostDomesticIdentifier(result.CodeText);
                Console.WriteLine($"Identifier valid: {isValid}");
            }
        }
    }

    /// <summary>
    /// Validates that the provided barcode text conforms to the Swiss Post domestic identifier format.
    /// The identifier must be 18 digits, optionally containing dot separators, and start with 98 or 99.
    /// </summary>
    /// <param name="codeText">The raw barcode text to validate.</param>
    /// <returns>True if the identifier is valid; otherwise, false.</returns>
    static bool ValidateSwissPostDomesticIdentifier(string codeText)
    {
        // Remove dot separators if present
        string digits = codeText.Replace(".", "");

        // Must be exactly 18 digits
        if (!Regex.IsMatch(digits, @"^\d{18}$"))
            return false;

        // Must start with 98 or 99
        if (!digits.StartsWith("98") && !digits.StartsWith("99"))
            return false;

        // Additional checksum validation can be performed here if needed.
        return true;
    }
}