using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Uji_Komponen_WinForm.Views
{
    public partial class SimpleTable : UserControl
    {
        private dynamic ds = null;
        private bool isReady = false;
        public object DataSource
        {
            get { return ds; }
            set
            {
                if (value == null) return;
                if (!(value is IList)) throw new ArgumentException("DataSource should be IList");
                ds = value;
                updateView();
            }
        }
        public SimpleTable()
        {
            InitializeComponent();
            isReady = true;
            updateView();
        }

        public void updateView()
        {
            if (!isReady) return;
            Debug.WriteLine("updating...");
            Controls.Clear();
            var list = DataSource as IList;
            if (ds == null || list.Count == 0)
            {
                return;
            }
            var referenceObj = list[0];
            var props = referenceObj.GetType().GetProperties();
            var columns = new Dictionary<string, List<object>>();
            foreach (var prop in props)
            {
                var name = prop.Name;
                foreach (var obj in list)
                {
                    if (!columns.ContainsKey(name)) columns[name] = new List<object>();
                    columns[name].Add(obj.GetType().GetProperty(name).GetValue(obj, null));
                }
            }
            var lastColPos = 0;
            var lastRowPos = 0;
            var padd = Padding.Empty;
            padd.All = 4;
            foreach (var key in columns.Keys)
            {
                var header = new Label();
                header.Location = new System.Drawing.Point(lastColPos, 0);
                header.AutoSize = true;
                header.Padding = padd;
                header.BorderStyle = BorderStyle.FixedSingle;
                Controls.Add(header);
                header.Text = key;
                lastRowPos = header.Height;
                var largestCol = header.Width;
                var datas = new List<Label>();
                foreach (var obj in columns[key])
                {
                    var data = new Label();
                    data.Location = new System.Drawing.Point(lastColPos, lastRowPos);
                    data.AutoSize = true;
                    data.Padding = padd;
                    data.BorderStyle = BorderStyle.FixedSingle;
                    Controls.Add(data);
                    data.Text = obj.ToString();
                    datas.Add(data);
                    lastRowPos += data.Height;
                    if (largestCol < data.Width)
                    {
                        largestCol = data.Width;
                    }
                }
                foreach (var dt in datas)
                {
                    dt.AutoSize = false;
                    dt.Width = largestCol;
                }
                header.AutoSize = false;
                header.Width = largestCol;
                lastColPos += largestCol;
            }
        }
    }
}
