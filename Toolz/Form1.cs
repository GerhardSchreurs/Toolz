using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Toolz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGo_Click(object sender, EventArgs e)
        {
            var text = tbInput.Text;
            var matches = Regex.Matches(text, @"\w+(?=;)");
            var o = "";

            for (var i = 0; i<matches.Count; i++)
            {
                var m = matches[i];
                o = $"{o}{m}={{{m}}}";

                if (i < matches.Count - 1)
                {
                    o = $"{o},";
                }
            }

            tbOutput.Text = o;

            tbOutput.Focus();
            tbOutput.SelectAll();
        }
    }
}
