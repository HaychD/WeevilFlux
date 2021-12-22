using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.IO;
using System.Threading;

namespace WeevilFlux
{
    public partial class Form2 : Form
    {

        private string weevilDef = "";

        public Form2(string def)
        {
            CheckForIllegalCrossThreadCalls = false;
            HttpWebRequest.DefaultWebProxy = new WebProxy();
            InitializeComponent();

            weevilDef = def;
            weevilObj.Movie = "https://bw-ps.com/BWClient2018/bwscripts/weevdefoutput2.swf?" + new Random().Next().ToString();
        }

        private void Form2_Shown(object sender, EventArgs e)
        {
            new Thread(() => {
                Thread.Sleep(3000);
                try { weevilObj.CallFunction("<invoke name=\"updateWeevilDefinition\" returntype=\"xml\"><arguments><string>" + weevilDef + "</string></arguments></invoke>"); }
                catch (Exception) { this.Close(); }
            }).Start();
        }
    }
}
