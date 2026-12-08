// Title: Cap ProcessorSettings MaxAdditionalAllowedThreads to Control Multithreading
// Description: Demonstrates how to limit the number of additional worker threads used by Aspose.BarCode's BarCodeReader for controlled multithreading.
// Category-Description: This example belongs to the Aspose.BarCode processing configuration category, illustrating how to adjust ProcessorSettings such as MaxAdditionalAllowedThreads. It shows the use of the BarCodeReader class to fine‑tune threading behavior, a common need when integrating barcode recognition into high‑performance or resource‑constrained applications.
// Prompt: Set ProcessorSettings.MaxAdditionalAllowedThreads to 2 to cap extra worker threads for controlled multithreading.
// Tags: barcode, multithreading, processor-settings, aspose.barcode, barcodereader

using System;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that configures the maximum number of additional allowed threads
/// for Aspose.BarCode's barcode recognition processor.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Sets the thread cap and reports the change.
    /// </summary>
    static void Main()
    {
        // Set the maximum number of additional worker threads to 2
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 2;

        // Inform the user that the setting has been applied
        Console.WriteLine("ProcessorSettings.MaxAdditionalAllowedThreads set to 2.");
    }
}