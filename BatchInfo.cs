using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;

namespace EE233.GraderDemo {
    public class BatchInfo : AssignmentInfo<BatchInfo> {

        private String fileName;
        private String pattern;
        private String description;
        private Boolean required;
        private Int16 count;

        public BatchInfo() {
            this.fileName = "";
        }

        public BatchInfo(String[] Chunks) {
            // TODO: Oof... fastest way to get it imported and parsed from a CSV file.  
            int i = 0;

            this.fileName = Chunks[0];            
            this.description = Chunks[1];
            if (Boolean.TryParse(Chunks[2], out this.required) == false) {
                System.Console.WriteLine("Warning: Failed to parse Required, using default!");
                this.required = false;
            } else {
                // Nothing yet...
            }
            if (Int16.TryParse(Chunks[3],out this.count) == false) {
                System.Console.WriteLine("Warning: Failed to parse Count, using default!");
                this.count = 0;
            } else {
                // Nothing yet...
            }
            this.pattern = "";            
            for (i = 4; i < (Chunks.Length - 1); i++) {
                this.pattern += Chunks[i] + ",";
            }
            this.pattern += Chunks[i];
        }

        public BatchInfo(string fileName, string pattern, string description, bool required, short count) {
            // TODO: Validate!
            this.fileName = fileName;
            this.pattern = pattern;
            this.description = description;
            this.required = required;
            this.count = count;
        }

        public string FileName { get => fileName; set => fileName = value; }
        public string Pattern { get => pattern; set => pattern = value; }
        public string Description { get => description; set => description = value; }
        public bool Required { get => required; set => required = value; }
        public short Count { get => count; set => count = value; }

        public static Boolean ImportBatchInfo(DataTable BatchInfoDataTable, String AssignmentName) {
            Boolean Results = false;
            String[] Lines;
            String[] Chunks;

            // TODO: Validate schema!
            if ((AssignmentName == null) || (AssignmentName.Length == 0) || (System.IO.File.Exists(AssignmentName + ".Settings\\" + AssignmentName + ".BatchInfo.csv") == false)) {
                System.Console.WriteLine("Error: Invalid AssignmentName!");
            } else if (( Lines = System.IO.File.ReadAllLines(AssignmentName + ".Settings\\" + AssignmentName + ".BatchInfo.csv") ).Length == 0) {
                System.Console.WriteLine("Error: No BatchInfo available!");
            } else {
                BatchInfoDataTable.Rows.Clear(); // Note: No foreign key dependencies harmed
                foreach (String Line in Lines) {
                    Chunks = Line.Split(",");
                    if (Chunks.Length != 5) {
                        System.Console.WriteLine("Warning: Unhandled Chunks length!  Expected: 5, Found: " + Chunks.Length + "!");
                        System.Console.WriteLine("Format: FileName,Description,Required,Count,Pattern");
                    } else if (FromInfoToDataTable(new BatchInfo(Chunks), BatchInfoDataTable) == false) {
                        System.Console.WriteLine("Error: Failed to ImportBatchInfo!");
                    } else {
                        System.Console.WriteLine("Note: Successful!");
                        Results = true;
                    }
                }
            }

            return (Results);
        }
        public static Boolean CheckBatchInfo(String StudentName, String FilePath, String FileName, DataRow[] BatchInfoRows, DataTable ResultInfoTable) {
            Boolean Results = false;
            String Batch;
            Regex BatchRegex;
            DataRow NewRow;
            MatchCollection BatchMatchCollection;

            if ((StudentName == null) || (StudentName.Length == 0)) {
                System.Console.WriteLine("Error: Invalid Student!");
            } else if ((FilePath == null) || (FilePath.Length == 0) || (System.IO.Directory.Exists(FilePath) == false)) {
                System.Console.WriteLine("Error: Invalid FilePath!");
            } else if ((FileName == null) || (FileName.Length == 0) || (System.IO.File.Exists(FilePath + "\\" + FileName) == false)) {
                System.Console.WriteLine("Error: Invalid FileName!");
            } else if ((FileName.EndsWith(".bat",StringComparison.Ordinal) == false)) {
                System.Console.WriteLine("Error: Invalid FileType (.bat expected)!");
            } else if (BatchInfoRows.Length == 0) { // TODO: Need a better check here...
                System.Console.WriteLine("Error: Invalid ExecutableInfo!");
            } else if ((ResultInfoTable == null) || (ResultInfoTable.Columns.Count == 0) ||
                (ResultInfoTable.Columns.Contains("StudentName") == false) ||
                (ResultInfoTable.Columns.Contains("FileName") == false) ||
                (ResultInfoTable.Columns.Contains("Comment") == false) ||
                (ResultInfoTable.Columns.Contains("RawScore") == false) ||
                (ResultInfoTable.Columns.Contains("DateTime") == false)) {
                System.Console.WriteLine("Error: Invalid ResultInfo!");
            } else {
                // System.IO.FileInfo BatchFileInfo = new System.IO.FileInfo(FilePath + "\\" + FileName);

                Batch = System.IO.File.ReadAllText(FilePath + "\\" + FileName);
                System.Console.WriteLine("Batch: " + Batch.Length);

                System.Console.WriteLine("Evaluating: " + BatchInfoRows.Length);
                foreach (DataRow BatchInfoRow in BatchInfoRows) {
                    System.Console.WriteLine("  Pattern: " + BatchInfoRow["Pattern"]);
                    System.Console.WriteLine("  Required: " + BatchInfoRow["Required"]);
                    System.Console.WriteLine("  Count: " + BatchInfoRow["Count"]);

                    NewRow = ResultInfoTable.NewRow();
                    NewRow["StudentName"] = StudentName;
                    NewRow["FileName"] = BatchInfoRow["FileName"];
                    NewRow["Description"] = BatchInfoRow["Description"];
                    NewRow["Comment"] = "";
                    NewRow["RawScore"] = 0;
                    NewRow["DateTime"] = System.DateTime.Now;
                    BatchRegex = new Regex(BatchInfoRow["Pattern"].ToString());

                    if ((Boolean)BatchInfoRow["Required"] == false) {
                        // TODO: revisit... extend for bonus...
                    } else if ((BatchMatchCollection = BatchRegex.Matches(Batch)).Count == 0) {
                        // TODO: No credit...
                        NewRow["Comment"] = "Warning: No match found!";
                    } else if (BatchMatchCollection.Count == (Int16)BatchInfoRow["Count"]) {
                        // NewRow["Comment"] = "Note: " + BatchMatchCollection[0].Value;
                        NewRow["Comment"] = "Note: Match found!";
                        NewRow["RawScore"] = ((Int16)BatchInfoRow["Count"]);
                    } else if (BatchMatchCollection.Count < (Int16)BatchInfoRow["Count"]) {
                        NewRow["Comment"] = "Note: Expected - " + (Int16)BatchInfoRow["Count"] + ", Found - " + BatchMatchCollection.Count;
                        NewRow["RawScore"] = (Int16)(BatchMatchCollection.Count / ((Int16)BatchInfoRow["Count"]));
                    } else {
                        NewRow["Comment"] = "Warning: Unhandled scenario in CheckSourceInfo!";
                    }
                    ResultInfoTable.Rows.Add(NewRow);
                }
                Results = true;
            }

            return (Results);
        }

    }
}
