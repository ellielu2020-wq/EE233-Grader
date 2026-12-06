        //static void Main(string[] args) {
        //    // String Root = "C:\\Users\\gmyers.GCM-LAPTOP02\\OneDrive - UAB - The University of Alabama at Birmingham\\Courses\\EE233\\Submissions";
        //    // String Root = "C:\\Users\\gmyers.GCM-LAPTOP02\\Documents\\Courses\\EE233\\Submissions";
        //    String Root = "C:\\Users\\gmyers.DESKTOP-54E11D3\\Documents\\Courses\\EE233\\Submissions";
        //    String Assignmentname = "";
        //    String MasterFilename = "";
        //    String BatchFilename = "";
        //    String OutputFilename = "";
        //    List<String> Filenames;
        //    List<AssignmentInfo> AssignmentInfos = new List<AssignmentInfo>();
        //    List<String> Studentpaths;
        //    DirectoryInfo DirectoryInfo;


        //    Console.WriteLine("args.Length = " + args.Length);
        //    for (int index = 0; index < args.Length; index++) {
        //        Console.WriteLine("index = " + index + ", args[index] = " + args[index]);
        //    }

        //    if ((args.Length == 2) && (String.Compare(args[0], "/SetupAssignmentInfos") == 0)) {
        //        Assignmentname = args[1];
        //        if (System.IO.Directory.Exists(Root) == false) {
        //            Console.WriteLine("Error: Root does not exist!");
        //        } else if (System.IO.Directory.Exists(Root + "\\" + Assignmentname) == false) {
        //            Console.WriteLine("Error: Assignment folder does not exist!");
        //        } else if (SetupAssignmentInfos(Root, Assignmentname, ref AssignmentInfos) == false) {
        //            Console.WriteLine("Error: Failed to SetupAssignmentInfo!");
        //        } else {
        //            Console.WriteLine("======================================================");
        //            foreach (AssignmentInfo Current in AssignmentInfos) {
        //                Console.Write(Current.toCSV());
        //            }
        //            Console.WriteLine("======================================================");
        //        }
        //    } else if ((args.Length == 2) && (String.Compare(args[0], "/FileCheck") == 0)) {
        //        Assignmentname = args[1];
        //        MasterFilename = args[1] + ".Test Suite\\" + args[1] + ".Files.txt";
        //        OutputFilename = Root + "\\" + Assignmentname + ".FileCheck.csv";

        //        if (System.IO.Directory.Exists(Root) == false) {
        //            Console.WriteLine("Error: Root does not exist!");
        //        } else if (System.IO.Directory.Exists(Root + "\\" + Assignmentname) == false) {
        //            Console.WriteLine("Error: Assignment folder does not exist!");
        //        } else if (System.IO.File.Exists(Root + "\\" + MasterFilename) == false) {
        //            Console.WriteLine("Error: No '" + MasterFilename + "' exists!");
        //        } else if (SetupAssignmentInfos(Root, Assignmentname, ref AssignmentInfos) == false) {
        //            Console.WriteLine("Error: Failed to SetupAssignmentInfo!");
        //        } else {
        //            Console.WriteLine("======================================================");
        //            Filenames = System.IO.File.ReadAllLines(Root + "\\" + MasterFilename).ToList<String>();
        //            System.IO.File.Delete(OutputFilename);

        //            foreach (AssignmentInfo CurrentInfo in AssignmentInfos) {
        //                Console.Write(CurrentInfo.toCSV());
        //                CurrentInfo.FileCheck(Filenames);

        //                foreach (AssignmentFileInfo CurrentFileInfo in CurrentInfo.FileInfos) {
        //                    Console.Write("  " + CurrentFileInfo.toCSV());
        //                }
        //            }
        //            Console.WriteLine("======================================================");
        //        }
        //    } else if ((args.Length == 4) && (String.Compare(args[0], "/BatchCheck") == 0)) {
        //        Assignmentname = args[1];
        //        MasterFilename = args[1] + ".TestSuite\\" + args[1] + ".Files.txt";
        //        BatchFilename = args[2];
        //        OutputFilename = args[3];

        //        StringBuilder OutputStringBuilder = new StringBuilder();

        //        if (System.IO.Directory.Exists(Root) == false) {
        //            Console.WriteLine("Error: Root does not exist!");
        //        } else if (System.IO.Directory.Exists(Root + "\\" + Assignmentname) == false) {
        //            Console.WriteLine("Error: Assignment folder does not exist!");
        //        } else if (System.IO.File.Exists(Root + "\\" + MasterFilename) == false) {
        //            Console.WriteLine("Error: No '" + MasterFilename + "' exists!");
        //        } else if (SetupAssignmentInfos(Root, Assignmentname, ref AssignmentInfos) == false) {
        //            Console.WriteLine("Error: Failed to SetupAssignmentInfo!");
        //        } else {
        //            Console.WriteLine("======================================================");
        //            Filenames = System.IO.File.ReadAllLines(Root + "\\" + MasterFilename).ToList<String>();
        //            System.IO.File.Delete(Root + "\\" + Assignmentname + ".FileCheck.csv");

        //            foreach (AssignmentInfo CurrentInfo in AssignmentInfos) {
        //                Console.Write(CurrentInfo.toCSV());
        //                CurrentInfo.FileCheck(Filenames);

        //                foreach (AssignmentFileInfo CurrentFileInfo in CurrentInfo.FileInfos) {
        //                    Console.Write("  " + CurrentFileInfo.toCSV());
        //                }

        //                CurrentInfo.BatchCheck(BatchFilename, OutputFilename);

        //                OutputStringBuilder.AppendLine("Username: " + CurrentInfo.UserName);
        //                OutputStringBuilder.AppendLine();
        //                OutputStringBuilder.AppendLine(CurrentInfo.OutputContents);
        //                OutputStringBuilder.AppendLine("======================================================");
        //            }

        //            System.IO.File.WriteAllText(Root + "\\" + Assignmentname + ".BatchCheck.out", OutputStringBuilder.ToString());
        //            Console.WriteLine("======================================================");
        //        }
        //    } else if ((args.Length == 2) && (String.Compare(args[0], "/CommentCheck") == 0)) {
        //        Assignmentname = args[1];
        //        MasterFilename = args[1] + ".Test Suite\\" + args[1] + ".Files.txt";
        //        OutputFilename = Root + "\\" + Assignmentname + ".FileCheck.csv";
        //        List<String> results = new List<string>();

        //        if (System.IO.Directory.Exists(Root) == false) {
        //            Console.WriteLine("Error: Root does not exist!");
        //        } else if (System.IO.Directory.Exists(Root + "\\" + Assignmentname) == false) {
        //            Console.WriteLine("Error: Assignment folder does not exist!");
        //        } else if (System.IO.File.Exists(Root + "\\" + MasterFilename) == false) {
        //            Console.WriteLine("Error: No '" + MasterFilename + "' exists!");
        //        } else if (SetupAssignmentInfos(Root, Assignmentname, ref AssignmentInfos) == false) {
        //            Console.WriteLine("Error: Failed to SetupAssignmentInfo!");
        //        } else {
        //            Console.WriteLine("======================================================");
        //            Filenames = System.IO.File.ReadAllLines(Root + "\\" + MasterFilename).ToList<String>();
        //            System.IO.File.Delete(OutputFilename);

        //            foreach (AssignmentInfo CurrentInfo in AssignmentInfos) {
        //                // Console.Write(CurrentInfo.toCSV());
        //                CurrentInfo.FileCheck(Filenames);

        //                foreach (AssignmentFileInfo CurrentFileInfo in CurrentInfo.FileInfos) {
        //                    if (CurrentFileInfo.FileType == AssignmentFileType.source) {
        //                        // Console.Write("  " + CurrentFileInfo.toCSV());
        //                        // Console.WriteLine(CurrentInfo.UserName + ": " + CurrentFileInfo.Filename + " has " + CurrentFileInfo.ParseCommentMain(ref results) + " Main matches.");
        //                        // Console.WriteLine(CurrentInfo.UserName + ": " + CurrentFileInfo.Filename + " has " + CurrentFileInfo.ParseCommentFunction(ref results) + " Function matches.");
        //                        // Console.WriteLine(CurrentInfo.UserName + ": " + CurrentFileInfo.Filename + " has " + CurrentFileInfo.ParseCommentInline(ref results) + " Inline matches.");
        //                        Console.WriteLine(CurrentInfo.UserName + ": " + CurrentFileInfo.Filename + " has " + CurrentFileInfo.ParseCommentBlock(ref results) + " Block matches.");

        //                    }
        //                }
        //            }
        //            Console.WriteLine("======================================================");
        //        }
        //    } else {
        //        // help();
        //    }

        //}

        //public static Boolean SetupAssignmentInfos(String Root, String AssignmentName, ref List<AssignmentInfo> AssignmentInfos) {
        //    AssignmentInfo AssignmentInfo;
        //    List<String> Studentpaths = new List<string>();
        //    DirectoryInfo DirectoryInfo;

        //    AssignmentInfos.Clear();
        //    Studentpaths = System.IO.Directory.EnumerateDirectories(Root + "\\" + AssignmentName).ToList();

        //    foreach (String Studentpath in Studentpaths) {
        //        Console.WriteLine(Studentpath);
        //        DirectoryInfo = new System.IO.DirectoryInfo(Studentpath);
        //        Console.WriteLine(DirectoryInfo.Name);

        //        AssignmentInfo = new EE233.AssignmentInfo(Root, AssignmentName, DirectoryInfo.Name);
        //        AssignmentInfos.Add(AssignmentInfo);
        //    }


        //    return (AssignmentInfos.Count > 0);
        //}