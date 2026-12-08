// Title: Read Structured Append File ID from Aztec Barcode and Save to Text File
// Description: The example loads an Aztec barcode image, extracts the Structured Append File ID, and writes it to a text file.
// Category-Description: This sample belongs to the Aspose.BarCode barcode recognition category, demonstrating how to use BarCodeReader with DecodeType.Aztec to access extended Aztec properties such as StructuredAppendFileId. Typical use cases include processing multi-part Aztec symbols where the file identifier is needed for reassembly. Developers often need to read barcode metadata and persist it for downstream workflows.
// Prompt: Read a supplied structured-append Aztec PNG and save its StructuredAppendFileId to a text file.
// Tags: aztec,structured-append,barcode,recognition,text-file,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a Structured Append File ID from an Aztec barcode image
/// and saving the value to a text file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Loads the image, extracts the StructuredAppendFileId,
    /// and writes it to the specified output file.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output text file
        string inputImagePath = "aztec.png";
        string outputTextPath = "AztecFileId.txt";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputImagePath))
        {
            Console.WriteLine($"Input file not found: {inputImagePath}");
            return;
        }

        // Set the decode type to Aztec for the reader
        BaseDecodeType decodeType = DecodeType.Aztec;

        // Initialize the barcode reader with the image and decode type
        using (BarCodeReader reader = new BarCodeReader(inputImagePath, decodeType))
        {
            bool anyFound = false;

            // Iterate through all detected barcodes (expecting at most one)
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                anyFound = true;

                // Retrieve the StructuredAppendFileId; handle null values gracefully
                string fileId = result.Extended.Aztec.StructuredAppendFileId;
                if (fileId == null)
                {
                    fileId = string.Empty;
                }

                // Write the File ID to the output text file
                File.WriteAllText(outputTextPath, fileId);
                Console.WriteLine($"StructuredAppendFileId saved to {outputTextPath}");

                break; // Stop after processing the first barcode
            }

            // Inform the user if no Aztec barcode was detected
            if (!anyFound)
            {
                Console.WriteLine("No Aztec barcode detected in the image.");
            }
        }
    }
}