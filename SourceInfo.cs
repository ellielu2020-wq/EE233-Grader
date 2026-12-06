using EE233.GraderDemo;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;

namespace EE233.GraderDemo {
    public class SourceInfo : AssignmentInfo<SourceInfo> {

        private String fileName;
        private String pattern;
        private String description;
        private Boolean required;
        private Int16 count;

        public SourceInfo() {
            this.fileName = "";
            this.pattern = "";
            this.description = "";
            this.required = false;
            this.count = 0;
        }

        public SourceInfo(String[] Chunks ) {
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
        public SourceInfo(string FileName, string Description, bool Required, short Count, string Pattern) {
            this.fileName = FileName;
            this.description = Description;            
            this.required = Required;
            this.count = Count;
            this.pattern = Pattern;            
        }

        public static Boolean ImportSourceInfo(DataTable SourceInfoDataTable, String AssignmentName) {
            Boolean Results = false;
            String[] Lines;
            String[] Chunks;

            // TODO: Validate schema!
            if ((AssignmentName == null) || (AssignmentName.Length == 0) || (System.IO.File.Exists(AssignmentName + ".Settings\\" + AssignmentName + ".SourceInfo.csv") == false)) {
                System.Console.WriteLine("Error: Invalid AssignmentName!");
            } else if (( Lines = System.IO.File.ReadAllLines(AssignmentName + ".Settings\\" + AssignmentName + ".SourceInfo.csv") ).Length == 0) {
                System.Console.WriteLine("Error: No SourceInfo available!");
            } else {
                SourceInfoDataTable.Rows.Clear(); // Note: No foreign key dependencies harmed
                foreach (String Line in Lines) {
                    Chunks = Line.Split(",");
                    if (Chunks.Length < 5) {
                        System.Console.WriteLine("Warning: Unhandled Chunks length!  Expected: 5+, Found: " + Chunks.Length + "!");
                        System.Console.WriteLine("Format: FileName,FileType");
                    } else if (FromInfoToDataTable(new SourceInfo(Chunks), SourceInfoDataTable) == false) {
                        System.Console.WriteLine("Error: Failed to ImportSourceInfo!");
                    } else {
                        System.Console.WriteLine("Note: Successful!");
                        Results = true;
                    }
                }
            }

            return (Results);
        }

        public static Boolean CheckSourceInfo(String StudentName, String FilePath, String FileName, DataRow[] SourceInfoRows, DataTable ResultInfoTable) {
            Boolean Results = false;
            String Source;
            Regex SourceRegex;
            DataRow NewRow;
            MatchCollection SourceMatchCollection;

            if ((StudentName == null) || (StudentName.Length == 0)) {
                System.Console.WriteLine("Error: Invalid Student!");
            } else if ((FilePath == null) || (FilePath.Length == 0) || (System.IO.Directory.Exists(FilePath) == false)) {
                System.Console.WriteLine("Error: Invalid FilePath!");
            } else if ((FileName == null) || (FileName.Length == 0) || (System.IO.File.Exists(FilePath + "\\" + FileName) == false)) {
                System.Console.WriteLine("Error: Invalid FileName!");
            } else if (SourceInfoRows.Length == 0) { // TODO: Need a better check here...
                System.Console.WriteLine("Error: Invalid SourceInfo!");
            } else if ((ResultInfoTable == null) || (ResultInfoTable.Columns.Count == 0) ||
                (ResultInfoTable.Columns.Contains("StudentName") == false) ||
                (ResultInfoTable.Columns.Contains("FileName") == false) ||
                (ResultInfoTable.Columns.Contains("Comment") == false) ||
                (ResultInfoTable.Columns.Contains("RawScore") == false) ||
                (ResultInfoTable.Columns.Contains("DateTime") == false)) {
                System.Console.WriteLine("Error: Invalid ResultInfo!");
            } else {                
                Source = System.IO.File.ReadAllText(FilePath + "\\" + FileName);
                System.Console.WriteLine("Source: " + Source.Length);

                System.Console.WriteLine("Evaluating: " + SourceInfoRows.Length);
                foreach (DataRow SourceInfoRow in SourceInfoRows) {
                    System.Console.WriteLine("  Pattern: " + SourceInfoRow["Pattern"]);
                    System.Console.WriteLine("  Required: " + SourceInfoRow["Required"]);
                    System.Console.WriteLine("  Count: " + SourceInfoRow["Count"]);

                    NewRow = ResultInfoTable.NewRow();
                    NewRow["StudentName"] = StudentName;
                    NewRow["FileName"] = SourceInfoRow["FileName"];
                    NewRow["Description"] = SourceInfoRow["Description"];
                    NewRow["Comment"] = "";
                    NewRow["RawScore"] = 0;
                    NewRow["DateTime"] = System.DateTime.Now;
                    SourceRegex = new Regex(SourceInfoRow["Pattern"].ToString());

                    if ((Boolean) SourceInfoRow["Required"] == false) {
                        // TODO: revisit... extend for bonus...
                    } else if ((SourceMatchCollection = SourceRegex.Matches( Source )).Count == 0 ) {
                        // TODO: No credit...
                        NewRow["Comment"] = "Warning: No match found!";
                    } else if ( SourceMatchCollection.Count == (Int16) SourceInfoRow["Count"] ) {
                        // NewRow["Comment"] = "Note: " + SourceMatchCollection[0].Value;
                        NewRow["Comment"] = "Note: Match found!";
                        NewRow["RawScore"] = ((Int16) SourceInfoRow["Count"]);
                    } else if ( SourceMatchCollection.Count < (Int16) SourceInfoRow["Count"] ) {
                        NewRow["Comment"] = "Note: Expected - " + (Int16) SourceInfoRow["Count"] + ", Found - " + SourceMatchCollection.Count;
                        NewRow["RawScore"] = (Int16) (SourceMatchCollection.Count / ((Int16) SourceInfoRow["Count"]));
                    } else if ( SourceMatchCollection.Count > (Int16) SourceInfoRow["Count"] ) {
                        NewRow["Comment"] = "Note: Expected - " + (Int16) SourceInfoRow["Count"] + ", Found - " + SourceMatchCollection.Count;
                        NewRow["RawScore"] = ((Int16) SourceInfoRow["Count"]);
                    } else {
                        NewRow["Comment"] = "Warning: Unhandled scenario in CheckSourceInfo!";
                    }                        
                    ResultInfoTable.Rows.Add(NewRow);
                }

                Results = true;
            }
            return( Results );
        }

    }
}
