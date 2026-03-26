using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.Shared;
using System.Web.Mail;

namespace SpecalistHospitalSystem.Reports.Master_Reports
{
    public partial class frm_Report_Viewer_For_All_Masters : Form
    {
        public frm_Report_Viewer_For_All_Masters()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                //((CrystalDecisions.CrystalReports.Engine.ReportDocument)this.crystalReportViewer1.ReportSource).ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat,"C:\\tmp\\Login.pdf");

                ////mail
                //sendmail();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void sendmail()
        {
            //try
            //{
            //    //SmtpMail.SmtpServer.Insert(0, "your hostname");
            //    //MailMessage Msg = new MailMessage();
            //    //Msg.To = "to address here";
            //    //Msg.From = "from address here";
            //    //Msg.Subject = "Crystal Report Attachment ";
            //    //Msg.Body = "Crystal Report Attachment ";
            //    //Msg.Attachments.Add(new MailAttachment("C:\\tmp\\Login.pdf"));
            //    //System.Web.Mail.SmtpMail.Send(Msg);

            //    System.Net.Mail.MailMessage m = new System.Net.Mail.MailMessage();
            //    using (m)
            //    {

            //        m.To.Add("vmaharnawar@gmail.com");
            //        //if (!string.IsNullOrEmpty(cc))
            //        //    m.CC.Add(cc);
            //        m.Subject = "test...";
            //        //m.Body = body;
            //        //m.IsBodyHtml = isBodyHtml;
            //        if (!string.IsNullOrEmpty(attachmentName))
            //            m.Attachments.Add(new System.Net.Mail.Attachment(reportDocument.ExportToStream(format), attachmentName + ext));

            //        System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
            //        client.Send(m);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}
        }
    }
}
