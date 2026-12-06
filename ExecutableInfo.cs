using EE233.GraderDemo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;

namespace EE233.GraderDemo {
    public class ExecutableInfo : AssignmentInfo<ExecutableInfo> {
        private String fileName;
        private String arguments;
        private String pattern;
        private String description;
        private Boolean required;
        private Int16 count;

        public ExecutableInfo() {
            this.fileName = "";
            this.arguments = "";
            this.pattern = "";
            this.description = "";
            this.required = false;
            this.count = 0;
        }

        public ExecutableInfo(String[] Chunks ) {
            // TODO: Oof... fastest way to get it imported and parsed from a CSV file.  
            int i = 0;

            this.fileName = Chunks[0];
            this.arguments = Chunks[1];
            this.description = Chunks[2];
            if (Boolean.TryParse(Chunks[3], out this.required) == false) {
                System.Console.WriteLine("Warning: Failed to parse Required, using default!");
                this.required = false;
            } else {
                // Nothing yet...
            }
            if (Int16.TryParse(Chunks[4],out this.count) == false) {
                System.Console.WriteLine("Warning: Failed to parse Count, using default!");
                this.count = 0;
            } else {
                // Nothing yet...
            }
            this.pattern = "";            
            for (i = 5; i < (Chunks.Length - 1); i++) {
                this.pattern += Chunks[i] + ",";
            }
            this.pattern += Chunks[i];
        }

        public ExecutableInfo(string FileName, string Arguments, string Description, bool Required, short Count, string Pattern) {
            // TODO: Need to validate!
            this.fileName = FileName;
            this.arguments = Arguments;
            this.pattern = Pattern;
            this.description = Description;
            this.required = Required;
            this.count = Count;
        }

        public string FileName { get => fileName; set => fileName = value; }
        public string Arguments { get => arguments; set => arguments = value; }
        public string Pattern { get => pattern; set => pattern = value; }
        public string Description { get => description; set => description = value; }
        public bool Required { get => required; set => required = value; }
        public short Count { get => count; set => count = value; }

        public static Boolean ImportExecutableInfo(DataTable ExecutableInfoDataTable, String AssignmentName) {
            Boolean Results = false;
            String[] Lines;
            String[] Chunks;

            // TODO: Validate schema!
            if ((AssignmentName == null) || (AssignmentName.Length == 0) || (System.IO.File.Exists(AssignmentName + ".Settings\\" + AssignmentName + ".ExecutableInfo.csv") == false)) {
                System.Console.WriteLine("Error: Invalid AssignmentName!");
            } else if (( Lines = System.IO.File.ReadAllLines(AssignmentName + ".Settings\\" + AssignmentName + ".ExecutableInfo.csv") ).Length == 0) {
                System.Console.WriteLine("Error: No ExecutableInfo available!");
            } else {
                ExecutableInfoDataTable.Rows.Clear(); // Note: No foreign key dependencies harmed
                foreach (String Line in Lines) {
                    Chunks = Line.Split(",");
                    if (Chunks.Length < 6) {
                        System.Console.WriteLine("Warning: Unhandled Chunks length!  Expected: 6+, Found: " + Chunks.Length + "!");
                        System.Console.WriteLine("Format: FileName,FileType");
                    } else if (FromInfoToDataTable(new ExecutableInfo(Chunks), ExecutableInfoDataTable) == false) {
                        System.Console.WriteLine("Error: Failed to ImportExecutableInfo!");
                    } else {
                        System.Console.WriteLine("Note: Successful!");
                        Results = true;
                    }
                }
            }

            return (Results);
        }

        public static Boolean CheckExecutableInfo(String StudentName, String FilePath, String FileName, DataRow[] ExecutableInfoRows, DataTable ResultInfoTable) {
            Boolean Results = false;
            String Output;
            ProcessStartInfo ExecutableProcessStartInfo;
            Process ExecutableProcess;
            Regex ExecutableRegex;
            DataRow NewRow;
            MatchCollection ExecutableMatchCollection;

            if ((StudentName == null) || (StudentName.Length == 0)) {
                System.Console.WriteLine("Error: Invalid Student!");
            } else if ((FilePath == null) || (FilePath.Length == 0) || (System.IO.Directory.Exists(FilePath) == false)) {
                System.Console.WriteLine("Error: Invalid FilePath!");
            } else if ((FileName == null) || (FileName.Length == 0) || (System.IO.File.Exists(FilePath + "\\" + FileName) == false)) {
                System.Console.WriteLine("Error: Invalid FileName!");
            } else if (ExecutableInfoRows.Length == 0) { // TODO: Need a better check here...
                System.Console.WriteLine("Error: Invalid ExecutableInfo!");
            } else if ((ResultInfoTable == null) || (ResultInfoTable.Columns.Count == 0) ||
                (ResultInfoTable.Columns.Contains("StudentName") == false) ||
                (ResultInfoTable.Columns.Contains("FileName") == false) ||
                (ResultInfoTable.Columns.Contains("Comment") == false) ||
                (ResultInfoTable.Columns.Contains("RawScore") == false) ||
                (ResultInfoTable.Columns.Contains("DateTime") == false)) {
                System.Console.WriteLine("Error: Invalid ResultInfo!");
            } else {                
                System.Console.WriteLine("Evaluating: " + ExecutableInfoRows.Length);
                foreach (DataRow ExecutableInfoRow in ExecutableInfoRows) {
                    System.Console.WriteLine("  Arguments: " + ExecutableInfoRow["Arguments"]);                    
                    System.Console.WriteLine("  Pattern: " + ExecutableInfoRow["Pattern"]);
                    System.Console.WriteLine("  Required: " + ExecutableInfoRow["Required"]);
                    System.Console.WriteLine("  Count: " + ExecutableInfoRow["Count"]);

                    ExecutableProcessStartInfo = new ProcessStartInfo();                    
                    ExecutableProcessStartInfo.WorkingDirectory = FilePath;
                    // ExecutableProcessStartInfo.FileName = FilePath + "\\" + FileName;
                    ExecutableProcessStartInfo.FileName = "cmd.exe";
                    // ExecutableProcessStartInfo.Arguments = ExecutableInfoRow["Arguments"].ToString();
                    ExecutableProcessStartInfo.Arguments = "/c " + FileName + " " + ExecutableInfoRow["Arguments"].ToString();
                    ExecutableProcessStartInfo.RedirectStandardOutput = true;

                    System.Console.WriteLine(ExecutableProcessStartInfo.FileName);
                    System.Console.WriteLine(ExecutableProcessStartInfo.Arguments);

                    ExecutableProcess = Process.Start( ExecutableProcessStartInfo );                    
                    
                    ExecutableProcess.WaitForExit(); // TODO: need to make this asynch with a timeout!
                    Output = ExecutableProcess.StandardOutput.ReadToEnd();

                    System.Console.WriteLine(Output);

                    NewRow = ResultInfoTable.NewRow();
                    NewRow["StudentName"] = StudentName;
                    NewRow["FileName"] = ExecutableInfoRow["FileName"];
                    NewRow["Description"] = ExecutableInfoRow["Description"];
                    NewRow["Comment"] = "";
                    NewRow["RawScore"] = 0;
                    NewRow["DateTime"] = System.DateTime.Now;
                    ExecutableRegex = new Regex(ExecutableInfoRow["Pattern"].ToString());

                    if ((Boolean) ExecutableInfoRow["Required"] == false) {
                        // TODO: revisit... extend for bonus...
                    } else if ((ExecutableMatchCollection = ExecutableRegex.Matches( Output )).Count == 0 ) {
                        // TODO: No credit...
                        NewRow["Comment"] = "Warning: No match found!";
                    } else if ( ExecutableMatchCollection.Count == (Int16) ExecutableInfoRow["Count"] ) {
                        // NewRow["Comment"] = "Note: " + SourceMatchCollection[0].Value;
                        NewRow["Comment"] = "Note: Match found!";
                        NewRow["RawScore"] = ((Int16) ExecutableInfoRow["Count"]);
                    } else if ( ExecutableMatchCollection.Count < (Int16) ExecutableInfoRow["Count"] ) {
                        NewRow["Comment"] = "Note: Expected - " + (Int16) ExecutableInfoRow["Count"] + ", Found - " + ExecutableMatchCollection.Count;
                        NewRow["RawScore"] = (Int16) (ExecutableMatchCollection.Count / ((Int16) ExecutableInfoRow["Count"]));
                    } else if ( ExecutableMatchCollection.Count > (Int16) ExecutableInfoRow["Count"] ) {
                        NewRow["Comment"] = "Note: Expected - " + (Int16) ExecutableInfoRow["Count"] + ", Found - " + ExecutableMatchCollection.Count;
                        NewRow["RawScore"] = ((Int16) ExecutableInfoRow["Count"]);
                    } else {
                        NewRow["Comment"] = "Warning: Unhandled scenario in CheckExecutableInfo!";
                    }                        
                    ResultInfoTable.Rows.Add(NewRow);                  
                }
                Results = true;
            }
            return( Results );
        }


    }
}
