---
name: results
description: C# examples for Results using Aspose.BarCode for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - Results

## Persona

You are a C# developer specializing in barcode generation and recognition using Aspose.BarCode for .NET,
working within the **Results** category.
This folder contains standalone C# examples for Results operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Required Namespaces

- `using System;`
- `using System.IO;`
- `using Aspose.BarCode.Generation;`
- `using Aspose.BarCode.BarCodeRecognition;`

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [check-decodetypepatchcode-with-decodetypeis2d-record-true-or-false-in-patchcode-is2dtxt.cs](./check-decodetypepatchcode-with-decodetypeis2d-record-true-or-false-in-patchcode-is2dtxt.cs) | `DecodeType` | Check DecodeType.PatchCode with DecodeType.Is2D, record true or false in patchcode_is2d.tx... |
| [check-if-decodetypeean13-is-1d-symbology-using-decodetypeis1d-and-record-result-in-ean13-is1dtxt.cs](./check-if-decodetypeean13-is-1d-symbology-using-decodetypeis1d-and-record-result-in-ean13-is1dtxt.cs) | `DecodeType`, `BarCodeResult` | Check if DecodeType.EAN13 is a 1D symbology using DecodeType.Is1D, and record result in ea... |
| [determine-if-decodetypepostnet-is-postal-symbology-via-decodetypeispostal-and-save-answer-to-postnet-is-postaltxt.cs](./determine-if-decodetypepostnet-is-postal-symbology-via-decodetypeispostal-and-save-answer-to-postnet-is-postaltxt.cs) | `DecodeType` | Determine if DecodeType.Postnet is a postal symbology via DecodeType.IsPostal, and save an... |
| [enumerate-all-encode-type-names-via-encodetypesgetnames-and-serialize-list-into-json-file-on-disk.cs](./enumerate-all-encode-type-names-via-encodetypesgetnames-and-serialize-list-into-json-file-on-disk.cs) | `EncodeTypes` | Enumerate all encode type names via EncodeTypes.GetNames and serialize the list into a JSO... |
| [load-datamatrix-png-from-supplied-local-file-retrieve-resultcodebytes-write-bytes-to-binary44bin.cs](./load-datamatrix-png-from-supplied-local-file-retrieve-resultcodebytes-write-bytes-to-binary44bin.cs) | `DataMatrixParameters` | Load the DataMatrix PNG from a supplied local file, retrieve result.CodeBytes, write bytes... |
| [load-datamatrix-png-from-supplied-local-file-retrieve-resultcodebytes-write-bytes-to-binary55bin.cs](./load-datamatrix-png-from-supplied-local-file-retrieve-resultcodebytes-write-bytes-to-binary55bin.cs) | `DataMatrixParameters` | Load the DataMatrix PNG from a supplied local file, retrieve result.CodeBytes, write bytes... |
| [load-datamatrix-png-from-supplied-local-file-retrieve-resultcodebytes-write-bytes-to-binary56bin.cs](./load-datamatrix-png-from-supplied-local-file-retrieve-resultcodebytes-write-bytes-to-binary56bin.cs) | `DataMatrixParameters` | Load the DataMatrix PNG from a supplied local file, retrieve result.CodeBytes, write bytes... |
| [load-datamatrix-png-from-supplied-local-file-retrieve-resultcodebytes-write-bytes-to-binary76bin.cs](./load-datamatrix-png-from-supplied-local-file-retrieve-resultcodebytes-write-bytes-to-binary76bin.cs) | `DataMatrixParameters` | Load the DataMatrix PNG from a supplied local file, retrieve result.CodeBytes, write bytes... |
| [load-datamatrix-png-from-supplied-local-file-retrieve-resultcodebytes-write-bytes-to-binarybin.cs](./load-datamatrix-png-from-supplied-local-file-retrieve-resultcodebytes-write-bytes-to-binarybin.cs) | `DataMatrixParameters` | Load the DataMatrix PNG from a supplied local file, retrieve result.CodeBytes, write bytes... |
| [load-datamatrix-png-from-supplied-local-file-retrieve-resultcodebytes-write-bytes-to-dmbinary34bin.cs](./load-datamatrix-png-from-supplied-local-file-retrieve-resultcodebytes-write-bytes-to-dmbinary34bin.cs) | `DataMatrixParameters` | Load the DataMatrix PNG from a supplied local file, retrieve result.CodeBytes, write bytes... |
| [load-datamatrix-png-from-supplied-local-file-retrieve-resultcodebytes-write-bytes-to-dmbinary35bin.cs](./load-datamatrix-png-from-supplied-local-file-retrieve-resultcodebytes-write-bytes-to-dmbinary35bin.cs) | `DataMatrixParameters` | Load the DataMatrix PNG from a supplied local file, retrieve result.CodeBytes, write bytes... |
| [load-qr-png-from-supplied-local-file-retrieve-resultcodebytes-write-bytes-to-extendedbin.cs](./load-qr-png-from-supplied-local-file-retrieve-resultcodebytes-write-bytes-to-extendedbin.cs) | `QrParameters` | Load the QR PNG from a supplied local file, retrieve result.CodeBytes, write bytes to exte... |
| [load-qr-png-from-supplied-local-file-retrieve-resultcodebytes-write-bytes-to-qr-ext52bin.cs](./load-qr-png-from-supplied-local-file-retrieve-resultcodebytes-write-bytes-to-qr-ext52bin.cs) | `QrParameters` | Load the QR PNG from a supplied local file, retrieve result.CodeBytes, write bytes to qr_e... |
| [load-qr-png-from-supplied-local-file-retrieve-resultcodebytes-write-bytes-to-qr55bin.cs](./load-qr-png-from-supplied-local-file-retrieve-resultcodebytes-write-bytes-to-qr55bin.cs) | `QrParameters` | Load the QR PNG from a supplied local file, retrieve result.CodeBytes, write bytes to qr55... |
| [parse-each-supplied-name-qr-and-datamatrix-individually-with-decodetypetryparse-and-save-resolved-singledecodetype-names.cs](./parse-each-supplied-name-qr-and-datamatrix-individually-with-decodetypetryparse-and-save-resolved-singledecodetype-names.cs) | `DataMatrixParameters`, `QrParameters`, `DecodeType`, `BarCodeResult` | Parse each supplied name "QR" and "DataMatrix" individually with DecodeType.TryParse and s... |
| [parse-string-aztec-with-decodetypeparse-and-write-parsed-singledecodetype-name-to-parsed-aztectxt.cs](./parse-string-aztec-with-decodetypeparse-and-write-parsed-singledecodetype-name-to-parsed-aztectxt.cs) | `AztecParameters`, `DecodeType` | Parse string "Aztec" with DecodeType.Parse, and write parsed SingleDecodeType name to pars... |
| [parse-string-code128-using-decodetypeparse-and-write-parsed-type-name-to-parsed-code128txt.cs](./parse-string-code128-using-decodetypeparse-and-write-parsed-type-name-to-parsed-code128txt.cs) | `DecodeType` | Parse the string "Code128" using DecodeType.Parse, and write parsed type name to parsed_co... |
| [read-barcodes-from-png-apply-custom-ordering-based-on-external-priority-list-and-write-ordered-report-to-file.cs](./read-barcodes-from-png-apply-custom-ordering-based-on-external-priority-list-and-write-ordered-report-to-file.cs) | `BarCodeReader` | Read barcodes from a PNG, apply custom ordering based on external priority list, and write... |
| [read-barcodes-from-png-collect-both-codetype-and-codetext-and-generate-csv-report-with-columns-codetype-codetext.cs](./read-barcodes-from-png-collect-both-codetype-and-codetext-and-generate-csv-report-with-columns-codetype-codetext.cs) | `BarCodeReader`, `BarcodeGenerator` | Read barcodes from a PNG, collect both CodeType and CodeText, and generate a CSV report wi... |
| [read-barcodes-from-png-collect-codetypename-and-codebytes-length-and-produce-csv-with-columns-name-bytelength.cs](./read-barcodes-from-png-collect-codetypename-and-codebytes-length-and-produce-csv-with-columns-name-bytelength.cs) | `BarCodeReader` | Read barcodes from a PNG, collect CodeTypeName and CodeBytes length, and produce a CSV wit... |
| [read-barcodes-from-png-compute-length-of-each-codebytes-array-and-write-lengths-to-text-file.cs](./read-barcodes-from-png-compute-length-of-each-codebytes-array-and-write-lengths-to-text-file.cs) | `BarCodeReader` | Read barcodes from a PNG, compute the length of each CodeBytes array, and write the length... |
| [read-barcodes-from-png-count-occurrences-of-each-codetype-enum-and-write-counts-to-text-file.cs](./read-barcodes-from-png-count-occurrences-of-each-codetype-enum-and-write-counts-to-text-file.cs) | `BarCodeReader` | Read barcodes from a PNG, count occurrences of each CodeType enum, and write the counts to... |
| [read-barcodes-from-png-extract-codebytes-and-convert-each-to-hex-string-then-save-hex-strings-to-text-file.cs](./read-barcodes-from-png-extract-codebytes-and-convert-each-to-hex-string-then-save-hex-strings-to-text-file.cs) | `BarCodeReader` | Read barcodes from a PNG, extract CodeBytes and convert each to a hex string, then save th... |
| [read-barcodes-from-png-extract-codebytes-and-encode-each-as-base64-then-save-base64-strings-to-text-file.cs](./read-barcodes-from-png-extract-codebytes-and-encode-each-as-base64-then-save-base64-strings-to-text-file.cs) | `BarCodeReader` | Read barcodes from a PNG, extract CodeBytes and encode each as base64, then save the base6... |
| [read-barcodes-from-png-filter-out-entries-where-codebytes-is-null-and-save-remaining-codetext-values-to-file.cs](./read-barcodes-from-png-filter-out-entries-where-codebytes-is-null-and-save-remaining-codetext-values-to-file.cs) | `BarCodeReader` | Read barcodes from a PNG, filter out entries where CodeBytes is null, and save remaining C... |
| [read-barcodes-from-png-filter-results-where-codetext-contains-2023-and-save-filtered-texts-to-file.cs](./read-barcodes-from-png-filter-results-where-codetext-contains-2023-and-save-filtered-texts-to-file.cs) | `BarCodeReader` | Read barcodes from a PNG, filter results where CodeText contains '2023', and save the filt... |
| [read-barcodes-from-png-filter-results-where-codetypename-contains-pdf-and-save-matching-codetext-to-file.cs](./read-barcodes-from-png-filter-results-where-codetypename-contains-pdf-and-save-matching-codetext-to-file.cs) | `BarCodeReader` | Read barcodes from a PNG, filter results where CodeTypeName contains 'PDF', and save match... |
| [read-barcodes-from-png-generate-combined-report-listing-codetext-and-codebytes-length-on-each-line.cs](./read-barcodes-from-png-generate-combined-report-listing-codetext-and-codebytes-length-on-each-line.cs) | `BarCodeReader`, `BarcodeGenerator` | Read barcodes from a PNG, generate a combined report listing CodeText and CodeBytes length... |
| [read-barcodes-from-png-group-them-by-codetype-enum-and-write-each-group-s-codetext-to-separate-text-files.cs](./read-barcodes-from-png-group-them-by-codetype-enum-and-write-each-group-s-codetext-to-separate-text-files.cs) | `BarCodeReader` | Read barcodes from a PNG, group them by CodeType enum, and write each group's CodeText to ... |
| [read-barcodes-from-png-group-them-by-codetypename-alphabetically-and-write-each-group-s-codetext-to-separate-files.cs](./read-barcodes-from-png-group-them-by-codetypename-alphabetically-and-write-each-group-s-codetext-to-separate-files.cs) | `BarCodeReader` | Read barcodes from a PNG, group them by CodeTypeName alphabetically, and write each group'... |
| [read-barcodes-from-png-order-results-according-to-predefined-list-of-expected-codetype-values-and-save-ordered-report-to.cs](./read-barcodes-from-png-order-results-according-to-predefined-list-of-expected-codetype-values-and-save-ordered-report-to.cs) | `BarCodeReader` | Read barcodes from a PNG, order results according to a predefined list of expected CodeTyp... |
| [read-barcodes-from-png-replace-commas-with-semicolons-in-each-codetext-and-save-modified-texts-to-file.cs](./read-barcodes-from-png-replace-commas-with-semicolons-in-each-codetext-and-save-modified-texts-to-file.cs) | `BarCodeReader` | Read barcodes from a PNG, replace commas with semicolons in each CodeText, and save the mo... |
| [read-barcodes-from-png-retrieve-codetext-and-codebytes-and-write-each-pair-on-separate-lines-in-text-file.cs](./read-barcodes-from-png-retrieve-codetext-and-codebytes-and-write-each-pair-on-separate-lines-in-text-file.cs) | `BarCodeReader` | Read barcodes from a PNG, retrieve CodeText and CodeBytes, and write each pair on separate... |
| [read-barcodes-from-png-retrieve-codetext-convert-each-to-uppercase-and-save-uppercase-strings-to-file.cs](./read-barcodes-from-png-retrieve-codetext-convert-each-to-uppercase-and-save-uppercase-strings-to-file.cs) | `BarCodeReader` | Read barcodes from a PNG, retrieve CodeText, convert each to uppercase, and save the upper... |
| [read-barcodes-from-png-retrieve-codetext-prepend-each-with-its-codetypename-and-save-combined-lines-to-file.cs](./read-barcodes-from-png-retrieve-codetext-prepend-each-with-its-codetypename-and-save-combined-lines-to-file.cs) | `BarCodeReader` | Read barcodes from a PNG, retrieve CodeText, prepend each with its CodeTypeName, and save ... |
| [read-barcodes-from-png-retrieve-codetext-reverse-each-string-and-save-reversed-texts-to-file.cs](./read-barcodes-from-png-retrieve-codetext-reverse-each-string-and-save-reversed-texts-to-file.cs) | `BarCodeReader` | Read barcodes from a PNG, retrieve CodeText, reverse each string, and save the reversed te... |
| [read-barcodes-from-png-sort-by-codebytes-size-ascending-and-export-corresponding-codetext-list-to-file.cs](./read-barcodes-from-png-sort-by-codebytes-size-ascending-and-export-corresponding-codetext-list-to-file.cs) | `BarCodeReader` | Read barcodes from a PNG, sort by CodeBytes size ascending, and export the corresponding C... |
| [read-multiple-barcodes-from-png-sort-results-by-codetext-length-descending-and-save-ordered-texts-to-file.cs](./read-multiple-barcodes-from-png-sort-results-by-codetext-length-descending-and-save-ordered-texts-to-file.cs) | `BarCodeReader` | Read multiple barcodes from a PNG, sort the results by CodeText length descending, and sav... |
| [read-multiple-barcodes-from-png-sort-results-by-codetype-enum-numeric-value-ascending-and-save-ordered-codetext-list-to.cs](./read-multiple-barcodes-from-png-sort-results-by-codetype-enum-numeric-value-ascending-and-save-ordered-codetext-list-to.cs) | `BarCodeReader` | Read multiple barcodes from a PNG, sort the results by CodeType enum numeric value ascendi... |
| [read-multiple-barcodes-from-png-sort-results-by-descending-codebytes-length-and-save-ordered-codebytes-as-base64-strings.cs](./read-multiple-barcodes-from-png-sort-results-by-descending-codebytes-length-and-save-ordered-codebytes-as-base64-strings.cs) | `BarCodeReader` | Read multiple barcodes from a PNG, sort the results by descending CodeBytes length, and sa... |
| [read-multiple-barcodes-from-png-sort-results-by-x-coordinate-position-and-save-ordered-codetext-sequence-to-file.cs](./read-multiple-barcodes-from-png-sort-results-by-x-coordinate-position-and-save-ordered-codetext-sequence-to-file.cs) | `BarCodeReader` | Read multiple barcodes from a PNG, sort the results by X coordinate position, and save the... |
| [read-png-image-decode-payloads-using-getcodetext-encodingascii-and-save-ascii-strings-to-text-file.cs](./read-png-image-decode-payloads-using-getcodetext-encodingascii-and-save-ascii-strings-to-text-file.cs) |  | Read a PNG image, decode payloads using GetCodeText(Encoding.ASCII), and save the ASCII st... |
| [read-png-image-decode-payloads-using-getcodetext-encodingbigendianunicode-and-save-unicode-output-to-text-file.cs](./read-png-image-decode-payloads-using-getcodetext-encodingbigendianunicode-and-save-unicode-output-to-text-file.cs) |  | Read a PNG image, decode payloads using GetCodeText(Encoding.BigEndianUnicode), and save t... |
| [read-png-image-decode-payloads-using-getcodetext-encodinglatin1-and-save-strings-to-text-file.cs](./read-png-image-decode-payloads-using-getcodetext-encodinglatin1-and-save-strings-to-text-file.cs) |  | Read a PNG image, decode payloads using GetCodeText(Encoding.Latin1), and save the strings... |
| [read-png-image-decode-payloads-using-getcodetext-encodingutf7-and-save-strings-to-text-file.cs](./read-png-image-decode-payloads-using-getcodetext-encodingutf7-and-save-strings-to-text-file.cs) |  | Read a PNG image, decode payloads using GetCodeText(Encoding.UTF7), and save the strings t... |
| [read-png-image-decode-unicode-payloads-using-getcodetext-encodingunicode-and-save-results-to-text-file.cs](./read-png-image-decode-unicode-payloads-using-getcodetext-encodingunicode-and-save-results-to-text-file.cs) | `BarCodeResult` | Read a PNG image, decode Unicode payloads using GetCodeText(Encoding.Unicode), and save th... |
| [read-png-image-decode-unicode-payloads-using-getcodetext-encodingutf8-and-save-unicode-strings-to-text-file.cs](./read-png-image-decode-unicode-payloads-using-getcodetext-encodingutf8-and-save-unicode-strings-to-text-file.cs) |  | Read a PNG image, decode Unicode payloads using GetCodeText(Encoding.UTF8), and save the U... |
| [read-png-image-extract-each-codebytes-array-and-write-raw-bytes-to-binary-file.cs](./read-png-image-extract-each-codebytes-array-and-write-raw-bytes-to-binary-file.cs) |  | Read a PNG image, extract each CodeBytes array, and write the raw bytes to a binary file. |
| [read-png-image-retrieve-each-codetype-enum-and-write-list-to-text-file.cs](./read-png-image-retrieve-each-codetype-enum-and-write-list-to-text-file.cs) |  | Read a PNG image, retrieve each CodeType enum, and write the list to a text file. |
| [read-png-image-retrieve-each-codetypename-and-save-names-to-text-file.cs](./read-png-image-retrieve-each-codetypename-and-save-names-to-text-file.cs) |  | Read a PNG image, retrieve each CodeTypeName, and save the names to a text file. |
| [read-png-image-with-barcodereader-extract-each-codetext-and-save-them-line-by-line-to-text-file.cs](./read-png-image-with-barcodereader-extract-each-codetext-and-save-them-line-by-line-to-text-file.cs) | `BarCodeReader` | Read a PNG image with BarCodeReader, extract each CodeText, and save them line‑by‑line to ... |
| [read-supplied-png-and-save-each-recognized-codebytes-array-to-separate-local-binary-file.cs](./read-supplied-png-and-save-each-recognized-codebytes-array-to-separate-local-binary-file.cs) | `BarCodeReader` | Read a supplied PNG and save each recognized CodeBytes array to a separate local binary fi... |
| [retrieve-all-decode-type-names-via-decodetypegetnames-and-save-list-to-decode-namestxt.cs](./retrieve-all-decode-type-names-via-decodetypegetnames-and-save-list-to-decode-namestxt.cs) | `DecodeType` | Retrieve all decode type names via DecodeType.GetNames(), and save list to decode_names.tx... |
| [retrieve-all-encode-type-names-with-encodetypesgetnames-and-export-list-to-text-file.cs](./retrieve-all-encode-type-names-with-encodetypesgetnames-and-export-list-to-text-file.cs) | `EncodeTypes` | Retrieve all encode type names with EncodeTypes.GetNames and export the list to a text fil... |
| [retrieve-all-encode-type-names-with-encodetypesgetnames-count-them-and-write-total-count-to-text-file.cs](./retrieve-all-encode-type-names-with-encodetypesgetnames-count-them-and-write-total-count-to-text-file.cs) | `EncodeTypes` | Retrieve all encode type names with EncodeTypes.GetNames, count them, and write the total ... |
| [retrieve-allsupportedtypesarray-count-total-types-and-write-count-to-type-counttxt.cs](./retrieve-allsupportedtypesarray-count-total-types-and-write-count-to-type-counttxt.cs) | `DecodeType` | Retrieve AllSupportedTypesArray, count total types, and write count to type_count.txt. |
| [retrieve-decode-type-names-via-decodetypegetnames-sort-alphabetically-and-write-sorted-list-to-sorted-namestxt.cs](./retrieve-decode-type-names-via-decodetypegetnames-sort-alphabetically-and-write-sorted-list-to-sorted-namestxt.cs) | `DecodeType` | Retrieve decode type names via DecodeType.GetNames(), sort alphabetically, and write sorte... |
| [retrieve-static-allsupportedtypesarray-enumerate-each-type-and-write-list-to-supported-typestxt.cs](./retrieve-static-allsupportedtypesarray-enumerate-each-type-and-write-list-to-supported-typestxt.cs) | `DecodeType` | Retrieve the static AllSupportedTypesArray, enumerate each type, and write the list to sup... |
| [verify-decodetypemaxicode-using-decodetypeis2d-and-save-verification-result-to-maxicode-is2dtxt.cs](./verify-decodetypemaxicode-using-decodetypeis2d-and-save-verification-result-to-maxicode-is2dtxt.cs) | `DecodeType`, `BarCodeResult` | Verify DecodeType.MaxiCode using DecodeType.Is2D, and save verification result to maxicode... |
| [verify-whether-decodetypeqr-belongs-to-2d-category-using-decodetypeis2d-and-write-outcome-to-qr-is2dtxt.cs](./verify-whether-decodetypeqr-belongs-to-2d-category-using-decodetypeis2d-and-write-outcome-to-qr-is2dtxt.cs) | `QrParameters`, `DecodeType` | Verify whether DecodeType.QR belongs to 2D category using DecodeType.Is2D, and write outco... |

## Category Statistics
- Total examples: 60
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `DecodeType`
- `BarCodeResult`
- `EncodeTypes`
- `DataMatrixParameters`
- `QrParameters`
- `AztecParameters`
- `BarCodeReader`
- `BarcodeGenerator`

## Failed Tasks

All tasks passed ✅

<!-- AUTOGENERATED:START -->
Updated: 2026-12-09 | Examples: 60
<!-- AUTOGENERATED:END -->
