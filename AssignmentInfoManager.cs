using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace EE233.GraderDemo {
    public class AssignmentInfoManager {

        public static void AssignmentInfoDemo(string[] args) {
            DataSet AssignmentInfoDataSet;
            String AssignmentName;
            String FileName;
            String[] Lines;
            String[] Chunks;

            System.Console.WriteLine("Count: " + args.Length);
            for (int i = 0; i < args.Length; i++) {
                System.Console.WriteLine("args[" + i + "] = " + args[i]);
            }

            if (args.Length <= 0) {
                help();
            } else if ((args.Length == 3) && (String.Compare(args[0], "/AssignmentInfoManager", true) == 0) && (String.Compare(args[1], "/CleanDirectoryNames", true) == 0)) {
                CleanDirectoryNames(args[2]);
            } else if ((args.Length == 3) && (String.Compare(args[0], "/AssignmentInfoManager", true) == 0) && (String.Compare(args[1], "/InitializeDataSet", true) == 0)) {
                AssignmentName = args[2];
                if (InitializeDataSet(AssignmentName, out AssignmentInfoDataSet) == false) {
                    System.Console.WriteLine("Error: Failed to InitializeDataSet!");
                } else {
                    System.Console.WriteLine("Note: Successful!");
                }
            } else if ((args.Length == 3) && (String.Compare(args[0], "/AssignmentInfoManager", true) == 0) && (String.Compare(args[1], "/ImportDataSet", true) == 0)) {
                AssignmentName = args[2];
                AssignmentInfoDataSet = new DataSet("AssignmentInfoDataSet");
                if (ImportDataSet(AssignmentName, AssignmentInfoDataSet) == false) {
                    System.Console.WriteLine("Error: Failed to ImportDataSet!");
                } else {
                    System.Console.WriteLine("Note: Successful!");
                }
            } else if ((args.Length == 3) && (String.Compare(args[0], "/AssignmentInfoManager",true) == 0) && (String.Compare(args[1], "/ImportFileInfo",true) == 0)) {
                AssignmentName = args[2];
                AssignmentInfoDataSet = new DataSet("AssignmentInfoDataSet");

                if (ImportDataSet(AssignmentName, AssignmentInfoDataSet) == false) {
                    System.Console.WriteLine("Error: Failed to ImportDataSet!");
                } else if (AssignmentInfoDataSet.Tables.Contains("FileInfo") == false) {
                    System.Console.WriteLine("Error: No FileInfo table was found!");
                } else if (FileInfo.ImportFileInfo(AssignmentInfoDataSet.Tables["FileInfo"], AssignmentName) == false) {
                    System.Console.WriteLine("Error: Failed to ImportFileInfo!");
                } else if (ExportDataSet(AssignmentName, AssignmentInfoDataSet) == false) {
                    System.Console.WriteLine("Error: Failed to ExportDataSet!");
                } else {
                    System.Console.WriteLine("Note: Successful ImportFileInfo!");
                }
            } else if ((args.Length == 3) && (String.Compare(args[0], "/AssignmentInfoManager",true) == 0) && (String.Compare(args[1], "/ImportSourceInfo",true) == 0)) {
                AssignmentName = args[2];
                AssignmentInfoDataSet = new DataSet("AssignmentInfoDataSet");

                if (ImportDataSet(AssignmentName, AssignmentInfoDataSet) == false) {
                    System.Console.WriteLine("Error: Failed to ImportDataSet!");
                } else if (AssignmentInfoDataSet.Tables.Contains("SourceInfo") == false) {
                    System.Console.WriteLine("Error: No SourceInfo table was found!");
                } else if (SourceInfo.ImportSourceInfo(AssignmentInfoDataSet.Tables["SourceInfo"], AssignmentName) == false) {
                    System.Console.WriteLine("Error: Failed to ImportSourceInfo!");
                } else if (ExportDataSet(AssignmentName, AssignmentInfoDataSet) == false) {
                    System.Console.WriteLine("Error: Failed to ExportDataSet!");
                } else {
                    System.Console.WriteLine("Note: Successful ImportSourceInfo!");
                }

            } else if ((args.Length == 3) && (String.Compare(args[0], "/AssignmentInfoManager",true) == 0) && (String.Compare(args[1], "/ImportExecutableInfo",true) == 0)) {
                AssignmentName = args[2];
                AssignmentInfoDataSet = new DataSet("AssignmentInfoDataSet");

                if (ImportDataSet(AssignmentName, AssignmentInfoDataSet) == false) {
                    System.Console.WriteLine("Error: Failed to ImportDataSet!");
                } else if (AssignmentInfoDataSet.Tables.Contains("ExecutableInfo") == false) {
                    System.Console.WriteLine("Error: No ExecutableInfo table was found!");
                } else if (ExecutableInfo.ImportExecutableInfo(AssignmentInfoDataSet.Tables["ExecutableInfo"], AssignmentName) == false) {
                    System.Console.WriteLine("Error: Failed to ImportExecutableInfo!");
                } else if (ExportDataSet(AssignmentName, AssignmentInfoDataSet) == false) {
                    System.Console.WriteLine("Error: Failed to ExportDataSet!");
                } else {
                    System.Console.WriteLine("Note: Successful ImportExecutableInfo!");
                }

            } else if ((args.Length == 3) && (String.Compare(args[0], "/AssignmentInfoManager",true) == 0) && (String.Compare(args[1], "/ImportBatchInfo",true) == 0)) {
                AssignmentName = args[2];
                AssignmentInfoDataSet = new DataSet("AssignmentInfoDataSet");

                if (ImportDataSet(AssignmentName, AssignmentInfoDataSet) == false) {
                    System.Console.WriteLine("Error: Failed to ImportDataSet!");
                } else if (AssignmentInfoDataSet.Tables.Contains("BatchInfo") == false) {
                    System.Console.WriteLine("Error: No BatchInfo table was found!");
                } else if (BatchInfo.ImportBatchInfo(AssignmentInfoDataSet.Tables["BatchInfo"], AssignmentName) == false) {
                    System.Console.WriteLine("Error: Failed to ImportBatchInfo!");
                } else if (ExportDataSet(AssignmentName, AssignmentInfoDataSet) == false) {
                    System.Console.WriteLine("Error: Failed to ExportDataSet!");
                } else {
                    System.Console.WriteLine("Note: Successful ImportBatchInfo!");
                }

            } else if ((args.Length == 3) && (String.Compare(args[0], "/AssignmentInfoManager",true) == 0) && (String.Compare(args[1], "/ImportInputInfo",true) == 0)) {
                AssignmentName = args[2];
                AssignmentInfoDataSet = new DataSet("AssignmentInfoDataSet");

                if (ImportDataSet(AssignmentName, AssignmentInfoDataSet) == false) {
                    System.Console.WriteLine("Error: Failed to ImportDataSet!");
                } else if (AssignmentInfoDataSet.Tables.Contains("InputInfo") == false) {
                    System.Console.WriteLine("Error: No InputInfo table was found!");
                } else if (InputInfo.ImportInputInfo(AssignmentInfoDataSet.Tables["InputInfo"], AssignmentName) == false) {
                    System.Console.WriteLine("Error: Failed to ImportInputInfo!");
                } else if (ExportDataSet(AssignmentName, AssignmentInfoDataSet) == false) {
                    System.Console.WriteLine("Error: Failed to ExportDataSet!");
                } else {
                    System.Console.WriteLine("Note: Successful ImportInputInfo!");
                }

            } else if ((args.Length == 3) && (String.Compare(args[0], "/AssignmentInfoManager",true) == 0) && (String.Compare(args[1], "/ImportStudentInfo",true) == 0)) {
                AssignmentName = args[2];
                AssignmentInfoDataSet = new DataSet("AssignmentInfoDataSet");

                if (ImportDataSet(AssignmentName, AssignmentInfoDataSet) == false) {
                    System.Console.WriteLine("Error: Failed to ImportDataSet!");
                } else if (AssignmentInfoDataSet.Tables.Contains("StudentInfo") == false) {
                    System.Console.WriteLine("Error: No StudentInfo table was found!");
                } else if (StudentInfo.ImportStudentInfo(AssignmentInfoDataSet.Tables["StudentInfo"], AssignmentName) == false) {
                    System.Console.WriteLine("Error: Failed to ImportStudentInfo!");
                } else if (ExportDataSet(AssignmentName, AssignmentInfoDataSet) == false) {
                    System.Console.WriteLine("Error: Failed to ExportDataSet!");
                } else {
                    System.Console.WriteLine("Note: Successful ImportStudentInfo!");
                }

            } else if ((args.Length == 4 ) && (String.Compare(args[0], "/AssignmentInfoManager",true) == 0) && (String.Compare(args[1],"/EvaluateAssignmentInfo",true) == 0)) {
                AssignmentInfoDataSet = new DataSet("AssignmentInfoDataSet");
                String RootPath = args[2];
                AssignmentName = args[3];
                if (ImportDataSet(AssignmentName, AssignmentInfoDataSet) == false) {
                    System.Console.WriteLine("Error: Failed to ImportDataSet!");
                } else if (AssignmentInfoDataSet.Tables.Contains("ResultInfo") == false) {
                    System.Console.WriteLine("Error: No StudentInfo table was found!");
                } else if (EvaluateAssignmentInfo( RootPath, AssignmentName, AssignmentInfoDataSet) == false) {
                    System.Console.WriteLine("Error: Failed to EvaluateAssignmentInfo!");
                } else if (ExportDataSet(AssignmentName, AssignmentInfoDataSet) == false) {
                    System.Console.WriteLine("Error: Failed to ExportDataSet!");
                } else {
                    System.Console.WriteLine("Note: Successful EvaluateAssignmentInfo!");               
                }

            } else if ((args.Length == 3 ) && (String.Compare(args[0], "/AssignmentInfoManager",true) == 0) && (String.Compare(args[1],"/AggregateResultInfo",true) == 0)) {
                AssignmentInfoDataSet = new DataSet("AssignmentInfoDataSet");
                AssignmentName = args[2];

                if (ImportDataSet(AssignmentName, AssignmentInfoDataSet) == false) {
                    System.Console.WriteLine("Error: Failed to ImportDataSet!");
                } else if (AggregateResultInfo( AssignmentName, AssignmentInfoDataSet) == false) {
                    System.Console.WriteLine("Error: Failed to AggregateResultInfo!");
                } else if (ExportDataSet(AssignmentName, AssignmentInfoDataSet) == false) {
                    System.Console.WriteLine("Error: Failed to ExportDataSet!");
                } else {
                    System.Console.WriteLine("Note: Successful AggregateResultInfo!");               
                }

            } else {
                help();
            }
        }

        public static void CleanDirectoryNames(String RootPath) {
            // String OriginalDirectoryPath;           
            String NewDirectoryPath;
            String OriginalDirectoryName;
            String NewDirectoryName;
            String[] PathChunks;
            String[] NameChunks;

            foreach (String OriginalDirectoryPath in Directory.GetDirectories(RootPath)) {                
                PathChunks = OriginalDirectoryPath.Split("\\");
                OriginalDirectoryName = PathChunks.Last();
                NameChunks = OriginalDirectoryName.Split("_");
                NewDirectoryName = NameChunks.First();
                NewDirectoryPath = OriginalDirectoryPath.Replace( OriginalDirectoryName, NewDirectoryName );
                System.Console.WriteLine(OriginalDirectoryPath + " --> " + NewDirectoryPath);
                System.IO.Directory.Move(OriginalDirectoryPath,NewDirectoryPath );
            }
        }

        public static Boolean InitializeDataSet(String AssignmentName, out DataSet AssignmentInfoDataSet) {
            Boolean Results = false;

            AssignmentInfoDataSet = new DataSet("AssignmentInfoDataSet");
            ForeignKeyConstraint FileNameConstraint;
            ForeignKeyConstraint StudentNameConstraint;

            if ((AssignmentName == null) || (AssignmentName.Length == 0)) {
                System.Console.WriteLine("Error: Invalid AssignmentName!");
            } else {
                // ## FileInfo ##
                AssignmentInfoDataSet.Tables.Add("FileInfo");
                AssignmentInfoDataSet.Tables["FileInfo"].Columns.Add("AssignmentName", typeof(String));
                AssignmentInfoDataSet.Tables["FileInfo"].Columns.Add("FileName", typeof(String));
                AssignmentInfoDataSet.Tables["FileInfo"].Columns.Add("FileType", typeof(String));
                AssignmentInfoDataSet.Tables["FileInfo"].PrimaryKey = new DataColumn[] { AssignmentInfoDataSet.Tables["FileInfo"].Columns["FileName"] };

                // ## SourceInfo ##
                AssignmentInfoDataSet.Tables.Add("SourceInfo");
                AssignmentInfoDataSet.Tables["SourceInfo"].Columns.Add("FileName", typeof(String));
                AssignmentInfoDataSet.Tables["SourceInfo"].Columns.Add("Description", typeof(String));
                AssignmentInfoDataSet.Tables["SourceInfo"].Columns.Add("Pattern", typeof(String));
                AssignmentInfoDataSet.Tables["SourceInfo"].Columns.Add("Required", typeof(Boolean));
                AssignmentInfoDataSet.Tables["SourceInfo"].Columns.Add("Count", typeof(Int16));

                FileNameConstraint = new ForeignKeyConstraint("FK_FileInfo_SourceInfo", AssignmentInfoDataSet.Tables["FileInfo"].Columns["FileName"], AssignmentInfoDataSet.Tables["SourceInfo"].Columns["FileName"]);
                FileNameConstraint.DeleteRule = Rule.Cascade;
                FileNameConstraint.UpdateRule = Rule.Cascade;
                AssignmentInfoDataSet.Tables["SourceInfo"].Constraints.Add(FileNameConstraint);
                AssignmentInfoDataSet.EnforceConstraints = true;

                // ## ExecutableInfo ##
                AssignmentInfoDataSet.Tables.Add("ExecutableInfo");
                AssignmentInfoDataSet.Tables["ExecutableInfo"].Columns.Add("FileName", typeof(String));
                AssignmentInfoDataSet.Tables["ExecutableInfo"].Columns.Add("Arguments", typeof(String));
                AssignmentInfoDataSet.Tables["ExecutableInfo"].Columns.Add("Description", typeof(String));
                AssignmentInfoDataSet.Tables["ExecutableInfo"].Columns.Add("Pattern", typeof(String));
                AssignmentInfoDataSet.Tables["ExecutableInfo"].Columns.Add("Required", typeof(Boolean));
                AssignmentInfoDataSet.Tables["ExecutableInfo"].Columns.Add("Count", typeof(Int16));

                FileNameConstraint = new ForeignKeyConstraint("FK_FileInfo_ExecutableInfo", AssignmentInfoDataSet.Tables["FileInfo"].Columns["FileName"], AssignmentInfoDataSet.Tables["ExecutableInfo"].Columns["FileName"]);
                FileNameConstraint.DeleteRule = Rule.Cascade;
                FileNameConstraint.UpdateRule = Rule.Cascade;
                AssignmentInfoDataSet.Tables["ExecutableInfo"].Constraints.Add(FileNameConstraint);

                // ## BatchInfo ##
                AssignmentInfoDataSet.Tables.Add("BatchInfo");
                AssignmentInfoDataSet.Tables["BatchInfo"].Columns.Add("FileName", typeof(String));
                AssignmentInfoDataSet.Tables["BatchInfo"].Columns.Add("Description", typeof(String));
                AssignmentInfoDataSet.Tables["BatchInfo"].Columns.Add("Pattern", typeof(String));
                AssignmentInfoDataSet.Tables["BatchInfo"].Columns.Add("Required", typeof(Boolean));
                AssignmentInfoDataSet.Tables["BatchInfo"].Columns.Add("Count", typeof(Int16));

                FileNameConstraint = new ForeignKeyConstraint("FK_FileInfo_BatchInfo", AssignmentInfoDataSet.Tables["FileInfo"].Columns["FileName"], AssignmentInfoDataSet.Tables["BatchInfo"].Columns["FileName"]);
                FileNameConstraint.DeleteRule = Rule.Cascade;
                FileNameConstraint.UpdateRule = Rule.Cascade;
                AssignmentInfoDataSet.Tables["BatchInfo"].Constraints.Add(FileNameConstraint);

                // ## InputInfo ##
                AssignmentInfoDataSet.Tables.Add("InputInfo");
                AssignmentInfoDataSet.Tables["InputInfo"].Columns.Add("FileName", typeof(String));
                AssignmentInfoDataSet.Tables["InputInfo"].Columns.Add("Description", typeof(String));
                AssignmentInfoDataSet.Tables["InputInfo"].Columns.Add("Pattern", typeof(String));
                AssignmentInfoDataSet.Tables["InputInfo"].Columns.Add("Required", typeof(Boolean));
                AssignmentInfoDataSet.Tables["InputInfo"].Columns.Add("Count", typeof(Int16));

                FileNameConstraint = new ForeignKeyConstraint("FK_FileInfo_InputInfo", AssignmentInfoDataSet.Tables["FileInfo"].Columns["FileName"], AssignmentInfoDataSet.Tables["InputInfo"].Columns["FileName"]);
                FileNameConstraint.DeleteRule = Rule.Cascade;
                FileNameConstraint.UpdateRule = Rule.Cascade;
                AssignmentInfoDataSet.Tables["InputInfo"].Constraints.Add(FileNameConstraint);
            

                // ## StudentInfo ##
                AssignmentInfoDataSet.Tables.Add("StudentInfo");
                AssignmentInfoDataSet.Tables["StudentInfo"].Columns.Add("StudentName", typeof(String));
                AssignmentInfoDataSet.Tables["StudentInfo"].Columns.Add("RawScore", typeof(Int16));
                AssignmentInfoDataSet.Tables["StudentInfo"].Columns.Add("DateTime", typeof(DateTime));

                // ## ResultInfo ##
                AssignmentInfoDataSet.Tables.Add("ResultInfo");
                AssignmentInfoDataSet.Tables["ResultInfo"].Columns.Add("FileName", typeof(String));
                AssignmentInfoDataSet.Tables["ResultInfo"].Columns.Add("StudentName", typeof(String));
                AssignmentInfoDataSet.Tables["ResultInfo"].Columns.Add("RawScore", typeof(Int16));
                AssignmentInfoDataSet.Tables["ResultInfo"].Columns.Add("Description", typeof(String));
                AssignmentInfoDataSet.Tables["ResultInfo"].Columns.Add("Comment", typeof(String));
                AssignmentInfoDataSet.Tables["ResultInfo"].Columns.Add("DateTime", typeof(DateTime));
                FileNameConstraint = new ForeignKeyConstraint("FK_FileInfo_ResultInfo", AssignmentInfoDataSet.Tables["FileInfo"].Columns["FileName"], AssignmentInfoDataSet.Tables["ResultInfo"].Columns["FileName"]);
                StudentNameConstraint = new ForeignKeyConstraint("FK_StudentInfo_ResultInfo", AssignmentInfoDataSet.Tables["StudentInfo"].Columns["StudentName"], AssignmentInfoDataSet.Tables["ResultInfo"].Columns["StudentName"]);
                AssignmentInfoDataSet.Tables["ResultInfo"].Constraints.Add(FileNameConstraint);
                AssignmentInfoDataSet.Tables["ResultInfo"].Constraints.Add(StudentNameConstraint);
            
                AssignmentInfoDataSet.EnforceConstraints = true;

                // AssignmentInfoDataSet.WriteXml(AssignmentName + ".xml");
                // AssignmentInfoDataSet.WriteXmlSchema(AssignmentName + ".xsd");

                System.IO.Directory.CreateDirectory(AssignmentName + ".Settings");
                AssignmentInfoDataSet.WriteXml(AssignmentName + ".Settings\\" + AssignmentName + ".xml");
                AssignmentInfoDataSet.WriteXmlSchema(AssignmentName + ".Settings\\" + AssignmentName + ".xsd");

                Results = true;
            }

            return (Results);
        }
        
        public static Boolean ImportDataSet(String AssignmentName, DataSet AssignmentInfoDataSet) {
            Boolean Results = false;

            if ((AssignmentName == null) || (AssignmentName.Length == 0)) {
                System.Console.WriteLine("Error: Invalid AssignmentName!");
            } else if (System.IO.File.Exists(AssignmentName + ".Settings\\" + AssignmentName + ".xsd") == false) {
                System.Console.WriteLine("Error: Missing " + AssignmentName + ".Settings\\" + AssignmentName + ".xsd file!");
            } else if (System.IO.File.Exists(AssignmentName + ".Settings\\" + AssignmentName + ".xml") == false) {
                System.Console.WriteLine("Error: Missing " + AssignmentName + ".Settings\\" + AssignmentName + ".xml file!");
            } else {
                // TODO: Consider a MergeDataSet function as well...
                AssignmentInfoDataSet.Clear();
                AssignmentInfoDataSet.Tables.Clear();

                // AssignmentInfoDataSet.ReadXmlSchema(AssignmentName + ".xsd");
                // AssignmentInfoDataSet.ReadXml(AssignmentName + ".xml");

                AssignmentInfoDataSet.ReadXmlSchema(AssignmentName + ".Settings\\" + AssignmentName + ".xsd");
                AssignmentInfoDataSet.ReadXml(AssignmentName + ".Settings\\" + AssignmentName + ".xml");
                Results = true;
            }

            return (Results);
        }

        public static Boolean EvaluateAssignmentInfo(string RootPath, string AssignmentName, DataSet AssignmentInfoDataSet) {
            String FileRoot;
            String FileName;
            Boolean Results = false;

            // TODO: Need validation and better logic!

            AssignmentInfoDataSet.Tables["ResultInfo"].Rows.Clear();

            foreach (DataRow StudentInfoRow in AssignmentInfoDataSet.Tables["StudentInfo"].Rows) {
                System.Console.WriteLine("StudentName: " + StudentInfoRow["StudentName"]);
                System.Console.WriteLine("RawScore: " + StudentInfoRow["RawScore"]);
                System.Console.WriteLine("DateTime: " + StudentInfoRow["DateTime"]);

                foreach (DataRow FileInfoRow in AssignmentInfoDataSet.Tables["FileInfo"].Rows) {
                    System.Console.WriteLine("FileName: " + FileInfoRow["FileName"]);
                    System.Console.WriteLine("FileType: " + FileInfoRow["FileType"]);

                    // FileRoot = StudentPath + "\\" + AssignmentName + "\\" + FileInfoRow["FileName"].ToString();
                    // FileRoot = RootPath + "\\" + AssignmentName + "\\" + StudentName + "\\" + FileInfoRow["FileName"].ToString();
                    // FileRoot = RootPath + "\\" + AssignmentName + "\\" + StudentInfoRow["StudentName"] + "\\" + FileInfoRow["FileName"].ToString();
                    FileRoot = RootPath + "\\" + AssignmentName + "\\" + StudentInfoRow["StudentName"];
                    FileName = FileInfoRow["FileName"].ToString();
                        
                    System.Console.WriteLine(FileRoot);
                    if (FileInfoRow["FileType"] == null) {
                        System.Console.WriteLine("Error: null Type!");
                    } else if (String.Compare(FileInfoRow["FileType"].ToString(),"Source",true) == 0) {
                        DataRow[] SourceInfoRows = AssignmentInfoDataSet.Tables["SourceInfo"].Select("FileName = '" + FileInfoRow["FileName"] + "'");
                        System.Console.WriteLine("Results: " + SourceInfo.CheckSourceInfo(StudentInfoRow["StudentName"].ToString(), FileRoot, FileName, SourceInfoRows, AssignmentInfoDataSet.Tables["ResultInfo"]));
                    } else if (String.Compare(FileInfoRow["FileType"].ToString(),"Executable",true) == 0) {
                        DataRow[] ExecutableInfoRows = AssignmentInfoDataSet.Tables["ExecutableInfo"].Select("FileName = '" + FileInfoRow["FileName"] + "'");
                        System.Console.WriteLine("Results: " + ExecutableInfo.CheckExecutableInfo(StudentInfoRow["StudentName"].ToString(), FileRoot, FileName, ExecutableInfoRows, AssignmentInfoDataSet.Tables["ResultInfo"]));
                    } else if (String.Compare(FileInfoRow["FileType"].ToString(),"Batch",true) == 0) {
                        // System.Console.WriteLine("Warning: Batch type not yet handled!");
                        DataRow[] BatchInfoRows = AssignmentInfoDataSet.Tables["BatchInfo"].Select("FileName = '" + FileInfoRow["FileName"] + "'");
                        System.Console.WriteLine("Results: " + BatchInfo.CheckBatchInfo(StudentInfoRow["StudentName"].ToString(), FileRoot, FileName, BatchInfoRows, AssignmentInfoDataSet.Tables["ResultInfo"]));
                    } else if (String.Compare(FileInfoRow["FileType"].ToString(),"Input",true) == 0) {
                        // System.Console.WriteLine("Warning: Input type not yet handled!");
                        DataRow[] InputInfoRows = AssignmentInfoDataSet.Tables["InputInfo"].Select("FileName = '" + FileInfoRow["FileName"] + "'");
                        System.Console.WriteLine("Results: " + InputInfo.CheckInputInfo(StudentInfoRow["StudentName"].ToString(), FileRoot, FileName, InputInfoRows, AssignmentInfoDataSet.Tables["ResultInfo"]));
                    } else {
                        System.Console.WriteLine("Error: Unhandled type!");
                    }
                }
            }
            Results = true;

            return (Results);
        }

        public static Boolean AggregateResultInfo(String AssignmentName, DataSet AssignmentInfoDataSet) {
            Boolean Results = false;
            DataRow[] ResultInfoRows;
            String TextOutput;
            String CSVOutput;
            Int16 RawScore;


            if ((AssignmentName == null) || (AssignmentName.Length == 0)) {
                System.Console.WriteLine("Error: Invalid AssignmentName!");
            } else {
                CSVOutput = "";
                foreach (DataRow StudentInfoRow in AssignmentInfoDataSet.Tables["StudentInfo"].Rows) {
                    ResultInfoRows = AssignmentInfoDataSet.Tables["ResultInfo"].Select("StudentName = '" + StudentInfoRow["StudentName"] + "'");
                    TextOutput = "";
                    RawScore = 0;
                    foreach (DataRow ResultInfoRow in ResultInfoRows) {
                        TextOutput += ResultInfoRow["Comment"] + " ( " + ResultInfoRow["Description"] + " )" + System.Environment.NewLine;
                        RawScore += (Int16) ResultInfoRow["RawScore"];
                    }
                    StudentInfoRow["RawScore"] = RawScore;
                    TextOutput += System.Environment.NewLine + "RawScore: " + RawScore;

                    CSVOutput += StudentInfoRow["StudentName"] + "," + StudentInfoRow["RawScore"] + System.Environment.NewLine;

                    // System.IO.Directory.CreateDirectory("P1");
                    // System.IO.File.WriteAllText("P1\\" + StudentInfoRow["StudentName"] + ".txt", TextOutput);
                    System.IO.Directory.CreateDirectory( AssignmentName );
                    System.IO.File.WriteAllText(AssignmentName + "\\" + StudentInfoRow["StudentName"] + ".txt", TextOutput);

                    // System.IO.File.WriteAllText("P1.ResultInfo.csv", CSVOutput);
                    // System.IO.File.WriteAllText(AssignmentName + ".ResultInfo.csv", CSVOutput);
                    System.IO.File.WriteAllText(AssignmentName + ".Settings\\" + AssignmentName + ".ResultInfo.csv", CSVOutput);                    
                }
                Results = true;
            }
            return( Results );
        }

        public static Boolean ExportDataSet(String AssignmentName, DataSet AssignmentInfoDataSet) {
            Boolean Results = false;

            if ((AssignmentName == null) || (AssignmentName.Length == 0)) {
                System.Console.WriteLine("Error: Invalid AssignmentName!");
            } else {              
                // AssignmentInfoDataSet.WriteXmlSchema(AssignmentName + ".xsd");
                // AssignmentInfoDataSet.WriteXml(AssignmentName + ".xml");

                AssignmentInfoDataSet.WriteXmlSchema(AssignmentName + ".Settings\\" + AssignmentName + ".xsd");
                AssignmentInfoDataSet.WriteXml(AssignmentName + ".Settings\\" + AssignmentName + ".xml");
                Results = true;

            }
            return (Results);
        }

        public static void help() {
            System.String ExecutableName = System.AppDomain.CurrentDomain.FriendlyName;
            System.Console.WriteLine("Usage (AssignmentInfoManager):");                        
            System.Console.WriteLine(ExecutableName + " /AssignmentInfoManager /InitializeDataSet P1"); // 3
            System.Console.WriteLine(ExecutableName + " /AssignmentInfoManager /ImportDataSet P1"); // 3
            System.Console.WriteLine(ExecutableName + " /AssignmentInfoManager /ImportFileInfo P1"); // 3
            System.Console.WriteLine(ExecutableName + " /AssignmentInfoManager /ImportSourceInfo P1"); // 3
            System.Console.WriteLine(ExecutableName + " /AssignmentInfoManager /ImportExecutableInfo P1"); // 3
            System.Console.WriteLine(ExecutableName + " /AssignmentInfoManager /ImportBatchInfo P1"); // 3
            System.Console.WriteLine(ExecutableName + " /AssignmentInfoManager /ImportInputInfo P1"); // 3
            System.Console.WriteLine(ExecutableName + " /AssignmentInfoManager /ImportStudentInfo P1"); // 3
            System.Console.WriteLine(ExecutableName + " /AssignmentInfoManager /CleanDirectoryNames <RootPath>"); // 3
            System.Console.WriteLine(ExecutableName + " /AssignmentInfoManager /EvaluateAssignmentInfo <RootPath> P1"); // 3
            System.Console.WriteLine(ExecutableName + " /AssignmentInfoManager /AggregateResultInfo P1"); // 3            
        }

    }
}
