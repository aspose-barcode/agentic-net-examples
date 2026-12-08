// Title: Generate and Decode Mailmark 2D Type 9 Barcode, Extract CustomerContent to Text File
// Description: This example creates a Mailmark 2D Type 9 barcode, saves it as a PNG, reads it back using BarCodeReader with DecodeType.DataMatrix, parses the complex codetext to retrieve the CustomerContent, and writes that content to a UTF‑8 text file.
// Category-Description: Demonstrates Aspose.BarCode complex barcode generation and recognition for Mailmark 2D symbology. It showcases the use of ComplexBarcodeGenerator, BarCodeReader, and ComplexCodetextReader to handle Mailmark 2D Type 9 barcodes, a common requirement for postal automation and mail sorting systems. Developers looking for end‑to‑end examples of creating, decoding, and extracting data from complex barcodes will find this pattern useful.
// Prompt: Load PNG Type_9 barcode, decode with BarCodeReader DecodeType.DataMatrix, parse via ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: mailmark,datamatrix,complexbarcode,generation,recognition,customercontent,textfile,aspose.barcode,csharp

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generation of a Mailmark 2D Type 9 barcode, decoding it,
/// extracting the CustomerContent, and persisting the result to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs all steps from barcode creation to file output.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a unique temporary working directory for the demo files.
        // --------------------------------------------------------------------
        string workDir = Path.Combine(Path.GetTempPath(), "MailmarkDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define file paths for the generated PNG and the resulting text file.
        string barcodePath = Path.Combine(workDir, "Mailmark2DType9.png");
        string outputPath = Path.Combine(workDir, "CustomerContent.txt");

        // --------------------------------------------------------------------
        // Generate a Mailmark 2D Type 9 barcode containing sample CustomerContent.
        // --------------------------------------------------------------------
        var mailmark = new Mailmark2DCodetext
        {
            DataMatrixType = Mailmark2DType.Type_9,
            CustomerContent = "Sample Customer Content"
        };

        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Set a suitable X-dimension for the DataMatrix modules.
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(barcodePath);
        }

        // Verify that the barcode image was successfully created.
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // Read and decode the barcode using DataMatrix decoding mode.
        // --------------------------------------------------------------------
        string customerContent = null;
        using (var reader = new BarCodeReader(barcodePath, DecodeType.DataMatrix))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Attempt to parse the complex Mailmark 2D codetext.
                Mailmark2DCodetext decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded != null)
                {
                    customerContent = decoded.CustomerContent;
                    break; // Stop after the first successful decode.
                }
            }
        }

        // Handle the case where no suitable barcode was found.
        if (customerContent == null)
        {
            Console.WriteLine("No Mailmark 2D barcode detected or CustomerContent not found.");
            return;
        }

        // --------------------------------------------------------------------
        // Write the extracted CustomerContent to a UTF‑8 encoded text file.
        // --------------------------------------------------------------------
        try
        {
            File.WriteAllText(outputPath, customerContent, Encoding.UTF8);
            Console.WriteLine($"CustomerContent written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error writing output file: {ex.Message}");
        }
    }
}