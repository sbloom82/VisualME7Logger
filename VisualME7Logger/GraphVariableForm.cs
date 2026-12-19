using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace VisualME7Logger
{
    public partial class GraphVariableForm : Form
    {
        private GraphVariable GraphVariable { get; set; }
        public GraphVariableForm(GraphVariable variable)
        {
            InitializeComponent();
            this.cmbGraphVariableStyle.DataSource = Enum.GetValues(typeof(ChartDashStyle));
            this.GraphVariable = variable;
            this.LoadVariable();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            const int pad = 12;
            int right = 0;
            int bottom = 0;
            foreach (Control control in this.Controls)
            {
                right = Math.Max(right, control.Right);
                bottom = Math.Max(bottom, control.Bottom);
            }
            this.ClientSize = new Size(
                Math.Max(this.ClientSize.Width, right + pad),
                Math.Max(this.ClientSize.Height, bottom + pad));
        }

        private void LoadVariable()
        {
            txtGraphVariable.Text = GraphVariable.Variable;
            txtGraphVariableName.Text = GraphVariable.Name;
            nudGraphVariableMin.Value = GraphVariable.Min;
            nudGraphVariableMax.Value = GraphVariable.Max;
            txtGraphVariableColor.BackColor = GraphVariable.LineColor;
            nudGraphVariableThickness.Value = GraphVariable.LineThickness;
            chkGraphVariableActive.Checked = true;// GraphVariable.Active;
            cmbGraphVariableStyle.SelectedItem = GraphVariable.LineStyle;
            chkShowAxis.Checked = GraphVariable.ShowAxis;
        }

        private void SaveVariable()
        {
            GraphVariable.Name = txtGraphVariableName.Text;
            GraphVariable.Min = nudGraphVariableMin.Value;
            GraphVariable.Max = nudGraphVariableMax.Value;
            GraphVariable.LineColor = txtGraphVariableColor.BackColor;
            GraphVariable.LineThickness = (int)nudGraphVariableThickness.Value;
            GraphVariable.Active = chkGraphVariableActive.Checked;
            GraphVariable.LineStyle = (ChartDashStyle)cmbGraphVariableStyle.SelectedItem;
            GraphVariable.ShowAxis = chkShowAxis.Checked;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            SaveVariable();
            DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void btnCl_Cancelick(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void txtGraphVariableColor_Click(object sender, EventArgs e)
        {
            if (DialogResult.OK == this.colorDialog1.ShowDialog())
            {
                this.txtGraphVariableColor.BackColor = this.colorDialog1.Color;
            }
        }
    }
}
