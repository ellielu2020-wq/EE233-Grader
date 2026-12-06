using EE233.GraderDemo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;

namespace EE233.GraderDemo {
    public class InputInfo : AssignmentInfo<InputInfo> {

        private String fileName;
        private String pattern;
        private String description;
        private Boolean required;
        private Int16 count;

        public InputInfo() {
            this.fileName = "";
            this.pattern = "";
            this.description = "";
            this.required = false;
            this.count = 0;
        }

        public InputInfo(string[] Chunks) {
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

        public InputInfo(string FileName, string Description, bool Required, short Count, string Pattern) {
            // TODO: Validate!
            this.fileName = FileName;
            this.description = Description;
            this.required = Required;
            this.count = Count;
            this.pattern = Pattern;
        }

        public string FileName { get => fileName; set => fileName = value; }
        public string Pattern { get => pattern; set => pattern = value; }
        public string Description { get => description; set => description = value; }
        public bool Required { get => required; set => required = value; }
        public short Count { get => count; set => count = value; }

        public static Boolean ImportInputInfo(DataTable InputInfoDataTable, String AssignmentName) {
            Boolean Results = false;
            String[] Lines;
            String[] Chunks;

            // TODO: Validate schema!
            if ((AssignmentName == null) || (AssignmentName.Length == 0) || (System.IO.File.Exists(AssignmentName + ".Settings\\" + AssignmentName + ".InputInfo.csv") == false)) {
                System.Console.WriteLine("Error: Invalid AssignmentName!");
            } else if (( Lines = System.IO.File.ReadAllLines(AssignmentName + ".Settings\\" + AssignmentName + ".InputInfo.csv") ).Length == 0) {
                System.Console.WriteLine("Error: No InputInfo available!");
            } else {
                InputInfoDataTable.Rows.Clear(); // Note: No foreign key dependencies harmed
                foreach (String Line in Lines) {
                    Chunks = Line.Split(",");
                    if (Chunks.Length != 5) {
                        System.Console.WriteLine("Warning: Unhandled Chunks length!  Expected: 5, Found: " + Chunks.Length + "!");
                        System.Console.WriteLine("Format: FileName,Description,Required,Count,Pattern");
                    } else if (FromInfoToDataTable(new InputInfo(Chunks), InputInfoDataTable) == false) {
                        System.Console.WriteLine("Error: Failed to ImportInputInfo!");
                    } else {
                        System.Console.WriteLine("Note: Successful!");
                        Results = true;
                    }
                }
            }

            return (Results);
        }

        public static Boolean CheckInputInfo(String StudentName, String FilePath, String FileName, DataRow[] InputInfoRows, DataTable ResultInfoTable) {
            Boolean Results = false;
            String Input;
            Regex InputRegex;
            DataRow NewRow;
            MatchCollection InputMatchCollection;

            if ((StudentName == null) || (StudentName.Length == 0)) {
                System.Console.WriteLine("Error: Invalid Student!");
            } else if ((FilePath == null) || (FilePath.Length == 0) || (System.IO.Directory.Exists(FilePath) == false)) {
                System.Console.WriteLine("Error: Invalid FilePath!");
            } else if ((FileName == null) || (FileName.Length == 0) || (System.IO.File.Exists(FilePath + "\\" + FileName) == false)) {
                System.Console.WriteLine("Error: Invalid FileName!");
            } else if (InputInfoRows.Length == 0) { // TODO: Need a better check here...
                System.Console.WriteLine("Error: Invalid ExecutableInfo!");
            } else if ((ResultInfoTable == null) || (ResultInfoTable.Columns.Count == 0) ||
                (ResultInfoTable.Columns.Contains("StudentName") == false) ||
                (ResultInfoTable.Columns.Contains("FileName") == false) ||
                (ResultInfoTable.Columns.Contains("Comment") == false) ||
                (ResultInfoTable.Columns.Contains("RawScore") == false) ||
                (ResultInfoTable.Columns.Contains("DateTime") == false)) {
                System.Console.WriteLine("Error: Invalid ResultInfo!");
            } else {
                System.IO.FileInfo InputFileInfo = new System.IO.FileInfo(FilePath);
                if ((InputFileInfo.Extension.CompareTo("txt", StringComparison.OrdinalIgnoreCase) == 0) ||
                    (InputFileInfo.Extension.CompareTo("csv", StringComparison.OrdinalIgnoreCase) == 0)) {

                    Input = System.IO.File.ReadAllText(FilePath + "\\" + FileName);
                    System.Console.WriteLine("Input: " + Input.Length);

                    System.Console.WriteLine("Evaluating: " + InputInfoRows.Length);
                    foreach (DataRow InputInfoRow in InputInfoRows) {
                        System.Console.WriteLine("  Pattern: " + InputInfoRow["Pattern"]);
                        System.Console.WriteLine("  Required: " + InputInfoRow["Required"]);
                        System.Console.WriteLine("  Count: " + InputInfoRow["Count"]);

                        NewRow = ResultInfoTable.NewRow();
                        NewRow["StudentName"] = StudentName;
                        NewRow["FileName"] = InputInfoRow["FileName"];
                        NewRow["Description"] = InputInfoRow["Description"];
                        NewRow["Comment"] = "";
                        NewRow["RawScore"] = 0;
                        NewRow["DateTime"] = System.DateTime.Now;
                        InputRegex = new Regex(InputInfoRow["Pattern"].ToString());

                        if ((Boolean)InputInfoRow["Required"] == false) {
                            // TODO: revisit... extend for bonus...
                        } else if ((InputMatchCollection = InputRegex.Matches(Input)).Count == 0) {
                            // TODO: No credit...
                            NewRow["Comment"] = "Warning: No match found!";
                        } else if (InputMatchCollection.Count == (Int16)InputInfoRow["Count"]) {
                            // NewRow["Comment"] = "Note: " + InputMatchCollection[0].Value;
                            NewRow["Comment"] = "Note: Match found!";
                            NewRow["RawScore"] = ((Int16)InputInfoRow["Count"]);
                        } else if (InputMatchCollection.Count < (Int16)InputInfoRow["Count"]) {
                            NewRow["Comment"] = "Note: Expected - " + (Int16)InputInfoRow["Count"] + ", Found - " + InputMatchCollection.Count;
                            NewRow["RawScore"] = (Int16)(InputMatchCollection.Count / ((Int16)InputInfoRow["Count"]));
                        } else {
                            NewRow["Comment"] = "Warning: Unhandled scenario in CheckSourceInfo!";
                        }
                        ResultInfoTable.Rows.Add(NewRow);
                    }
                } else {
                    System.Console.WriteLine("Warning: Unsupported InputFile type!");
                }
                Results = true;
            }

            return (Results);
        }

    }
}
