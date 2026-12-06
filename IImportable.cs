using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Text;

namespace EE233.GraderDemo {
    public interface IImportable<T> {

        public static abstract Boolean FromDataRow(in DataRow NewRow, out T NewInfo);    

        public static abstract Boolean FromInfoToDataTable(in IExportable Info, DataTable InfoDataTable);

        public static abstract Boolean FromInfoToDataTable(in List<IExportable> Infos, DataTable InfoDataTable, out UInt16 Count);
        
    }

    public interface IExportable {
        public Boolean ToDataRow(DataRow NewRow);

        public String ToCustom();

    }

}
