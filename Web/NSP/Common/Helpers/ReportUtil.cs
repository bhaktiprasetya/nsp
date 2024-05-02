using System;
using System.Collections.Generic;
using System.Configuration;
using System.EnterpriseServices.CompensatingResourceManager;
using System.Linq;
using System.Web;
using System.Xml;
using Telerik.Reporting;
using Telerik.Reporting.XmlSerialization;
using Toyota.Common.Database;
using Toyota.Common.Web.Platform;

namespace NSP.Common.Helpers
{
    public class ReportUtil
    {

        

        public static ReportSource CreateReport(string reportPath, string sqlCommand,
            Telerik.Reporting.SqlDataSourceParameterCollection parameters = null,
            IDictionary<string,object> reportParameters = null,
            Telerik.Reporting.SqlDataSourceCommandType commandType = Telerik.Reporting.SqlDataSourceCommandType.StoredProcedure
        )
        {
            string connString = DatabaseManager.Instance.GetConnectionDescriptor("NSP").ConnectionString;
            var reportPackager = new ReportPackager();
            Telerik.Reporting.Report report = null;

            using (var sourceStream = System.IO.File.OpenRead(reportPath))
            {
                report = (Telerik.Reporting.Report)reportPackager.UnpackageDocument(sourceStream);
            }

            var sqlDS = report.GetDataSources().OfType<SqlDataSource>();

            foreach (var sqlDataSource in sqlDS)
            {
                sqlDataSource.ConnectionString = connString;
                sqlDataSource.SelectCommandType = commandType;
                sqlDataSource.SelectCommand = sqlCommand;
                sqlDataSource.CommandTimeout = 0;
                if (parameters != null)
                    sqlDataSource.Parameters.AddRange(parameters);
            }

            if (reportParameters != null)
            {
                foreach (ReportParameter rp in report.ReportParameters)
                {
                    rp.Value = reportParameters[rp.Name];
                }
            }
                //report.ReportParameters.AddRange(reportParameters);

            var irs = new InstanceReportSource() { ReportDocument = report };

            

            return irs;
        }
        public static Telerik.Reporting.Report CreateReport_Old(string reportPath, string sqlCommand,
            Telerik.Reporting.SqlDataSourceParameterCollection parameters = null,
            Telerik.Reporting.SqlDataSourceCommandType commandType = Telerik.Reporting.SqlDataSourceCommandType.StoredProcedure
        )
        {
            string connString = DatabaseManager.Instance.GetConnectionDescriptor("NSP").ConnectionString;
            Telerik.Reporting.Report rpt;
            //Telerik.Reporting.InstanceReportSource rpt = new Telerik.Reporting.InstanceReportSource();
            XmlReaderSettings settings;
            XmlReader xmlReader;
            ReportXmlSerializer xmlSerializer;
            Telerik.Reporting.SqlDataSource sqlDataSource;

            settings = new XmlReaderSettings();
            settings.IgnoreWhitespace = true;
            using (xmlReader = XmlReader.Create(reportPath, settings))
            {
                xmlSerializer = new ReportXmlSerializer();
                rpt = (Telerik.Reporting.Report)xmlSerializer.Deserialize(xmlReader);
            }

            sqlDataSource = (Telerik.Reporting.SqlDataSource)rpt.DataSource;

            sqlDataSource.ConnectionString = connString;
            sqlDataSource.SelectCommandType = commandType;
            sqlDataSource.SelectCommand = sqlCommand;
            sqlDataSource.CommandTimeout = 0;
            if (parameters != null)
                sqlDataSource.Parameters.AddRange(parameters);

            return rpt;
        }
    }
}