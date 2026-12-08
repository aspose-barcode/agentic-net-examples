// Title: Generate QR barcode, recognize it, and export XML state
// Description: Demonstrates creating a QR barcode, reading it from a stream, and obtaining the recognition result as an XML string.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to create barcodes, BarCodeReader to detect and decode them, and the ExportToXml method to retrieve the internal reader state. Developers working with barcode creation, scanning, or needing detailed recognition data often use these APIs to integrate barcode functionality into .NET applications.
// Prompt: Create a function that accepts an image stream, performs recognition, and returns the XML state as a string.
// Tags: qr, barcode, generation, recognition, xml, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode generation, recognition, and XML state extraction using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a QR code, recognizes it, and prints the XML state.
    /// </summary>
    static void Main()
    {
        // Generate a sample QR barcode and obtain its image as a stream
        using (var barcodeStream = new MemoryStream())
        {
            // Create a QR barcode with the text "Sample123"
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample123"))
            {
                // Save the generated barcode image to the memory stream in PNG format
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
            }

            // Reset stream position to the beginning before reading
            barcodeStream.Position = 0;

            // Recognize the barcode and retrieve the XML representation of the reader state
            string xmlState = RecognizeAndGetXmlState(barcodeStream);

            // Output the XML state to the console
            Console.WriteLine("Recognition XML State:");
            Console.WriteLine(xmlState);
        }
    }

    /// <summary>
    /// Recognizes barcodes in the provided image stream and returns the reader's XML state.
    /// </summary>
    /// <param name="imageStream">A seekable stream containing the barcode image.</param>
    /// <returns>XML string representing the recognition state.</returns>
    static string RecognizeAndGetXmlState(Stream imageStream)
    {
        // Ensure the stream is seekable and positioned at the beginning
        if (!imageStream.CanSeek)
            throw new ArgumentException("The provided stream must be seekable.", nameof(imageStream));

        imageStream.Position = 0;

        // Initialize the barcode reader for all supported types
        using (var reader = new BarCodeReader(imageStream, DecodeType.AllSupportedTypes))
        {
            // Perform recognition (optional, can be omitted if only state is needed)
            var results = reader.ReadBarCodes();

            // Export the reader state to XML in a memory stream
            using (var xmlStream = new MemoryStream())
            {
                reader.ExportToXml(xmlStream);
                xmlStream.Position = 0;

                // Read the XML content from the memory stream and return it
                using (var sr = new StreamReader(xmlStream))
                {
                    return sr.ReadToEnd();
                }
            }
        }
    }
}